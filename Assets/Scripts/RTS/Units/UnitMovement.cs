using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace RTS.Units
{
    public class UnitMovement : MonoBehaviour
    {
        [SerializeField] private NavMeshAgent agent;
        
        [Header("Jump")]
        [SerializeField, Min(0f)] private float jumpHeight = 1.5f;
        [SerializeField, Min(0.01f)] private float jumpDuration = 0.6f;
    
        [Header("Stuck Detection")]
        [SerializeField, Min(0.1f)]
        private float stuckTimeout = 2f;

        [SerializeField, Min(0.01f)]
        private float minProgressDistance = 0.1f;
        
        private readonly Queue<Vector3> waypoints = new();

        private bool hasDestination;

        private Coroutine jumpCoroutine;
        private bool isJumping;
        private bool replaceDestinationAfterJump;
        
        private float stuckTimer;
        private Vector3 lastProgressPosition;
        private int recoveryAttempts;

        public bool HasMoveOrder => hasDestination || isJumping;
        public bool IsJumping => isJumping;

        private void Start()
        {
            agent.autoTraverseOffMeshLink = false;
            agent.avoidancePriority = Random.Range(30, 71);
        }

        private void Update()
        {
            if (isJumping)
                return;

            if (ShouldStartJump())
            {
                jumpCoroutine = StartCoroutine(Jump());
                return;
            }
            
            if (!IsReadyToCheckDestination())
                return;

            if (!HasCompletePath())
            {
                HandleUnreachableDestination();
                return;
            }

            if (HasReachedDestination())
            {
                HandleDestinationReached();
                return;
            }

            CheckStuck();
        }
        
        public void Initialize(float movementSpeed)
        {
            agent.speed = movementSpeed;
        }

        public void SendTo(Vector3 desiredPosition)
        {
            if (!isActiveAndEnabled)
                return;
            
            waypoints.Clear();

            if (isJumping)
            {
                replaceDestinationAfterJump = true;
                waypoints.Enqueue(desiredPosition);
                return;
            }
            
            TryMoveTo(desiredPosition);
        }

        public void AddWaypoint(Vector3 desiredPosition)
        {
            if (!isActiveAndEnabled)
                return;
            
            if (hasDestination || isJumping)
            {
                waypoints.Enqueue(desiredPosition);
                return;
            }
            
            TryMoveTo(desiredPosition);
        }

        public bool TryCalculatePath(Vector3 destination, NavMeshPath path)
        {
            return agent.CalculatePath(destination, path) &&
                   path.status == NavMeshPathStatus.PathComplete;
        }

        public bool TryCalculatePath(Vector3 start, Vector3 destination, NavMeshPath path)
        {
            NavMeshQueryFilter filter = new NavMeshQueryFilter
            {
                agentTypeID = agent.agentTypeID,
                areaMask = agent.areaMask
            };

            for (int i = 0; i < 32; i++)
                filter.SetAreaCost(i, agent.GetAreaCost(i));

            return NavMesh.CalculatePath(start, destination, filter, path) &&
                   path.status == NavMeshPathStatus.PathComplete;
        }

        public void CancelMoveOrder()
        {
            waypoints.Clear();

            if (isJumping)
            {
                replaceDestinationAfterJump = true;
                return;
            }
            
            hasDestination = false;

            if (agent.isActiveAndEnabled && agent.isOnNavMesh)
                agent.ResetPath();
            
            ResetStuckDetection();
        }
        
        public void Stop()
        {
            if (jumpCoroutine != null)
            {
                StopCoroutine(jumpCoroutine);
                jumpCoroutine = null;
            }
            
            waypoints.Clear();
            
            hasDestination = false;
            isJumping = false;
            replaceDestinationAfterJump = false;

            if (agent.isActiveAndEnabled && agent.isOnNavMesh)
            {
                agent.ResetPath();
                agent.isStopped = true;
            }
            
            enabled = false;
        }

        private bool TryMoveTo(Vector3 destination)
        {
            ResetStuckDetection();
            
            hasDestination = agent.SetDestination(destination);

            if (!hasDestination)
            {
                agent.ResetPath();
                Debug.LogWarning("Failed to set destination.");
            }
            
            return hasDestination;
        }

        public Vector3 GetLastPlannedPosition()
        {
            if (waypoints.Count > 0)
                return waypoints.Last();
            
            if (hasDestination)
                return agent.destination;
            
            return agent.nextPosition;
        }

        public bool TryGetActivePath(out Vector3[] points)
        {
            points = null;
            
            if (!hasDestination || agent.pathPending || !agent.hasPath)
                return false;

            points = agent.path.corners;
            
            return true;
        }

        public bool TryGetActiveDestination(out Vector3 destination)
        {
            destination = agent.destination;
            return hasDestination && !replaceDestinationAfterJump;
        }

        public Vector3[] GetQueuedWaypoints()
        {
            return waypoints.ToArray();
        }
        
        private void MoveToNextWaypoint()
        {
            hasDestination = false;
            
            while (waypoints.Count > 0)
            {
                if (TryMoveTo(waypoints.Dequeue()))
                    return;
            }
        }
        
        private bool IsReadyToCheckDestination()
        {
            return hasDestination && !agent.pathPending;
        }

        private bool HasCompletePath()
        {
            return agent.pathStatus == NavMeshPathStatus.PathComplete;
        }
        
        private bool HasReachedDestination()
        {
            return agent.remainingDistance <= agent.stoppingDistance;
        }
        
        private void HandleUnreachableDestination()
        {
            Debug.LogWarning("Destination unreachable. Skipping.");
                
            agent.ResetPath();
            MoveToNextWaypoint();    
        }

        private void HandleDestinationReached()
        {
            Debug.Log("Reached destination!");

            MoveToNextWaypoint();
        }
        
        private bool ShouldStartJump()
        {
            return agent.isOnOffMeshLink;
        }
        
        private IEnumerator Jump()
        {
            isJumping = true;
            
            OffMeshLinkData linkData = agent.currentOffMeshLinkData;
            
            Vector3 start = transform.position;
            Vector3 end = linkData.endPos + Vector3.up * agent.baseOffset;

            agent.updateRotation = false;
            
            Vector3 direction = end - start;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(direction);
            
            float elapsed = 0f;
            while (elapsed < jumpDuration)
            {
                float t = elapsed / jumpDuration;
                
                transform.position = CalculateJumpPosition(start, end, t);
                
                elapsed += Time.deltaTime;
                yield return null;
            }
            
            transform.position = end;
            agent.CompleteOffMeshLink();
            agent.updateRotation = true;
            
            isJumping = false;
            jumpCoroutine = null;

            ApplyDeferredDestination();
        }

        private Vector3 CalculateJumpPosition(Vector3 start, Vector3 end, float t)
        {
            Vector3 position = Vector3.Lerp(start, end, t);
            position.y += 4f * jumpHeight * t * (1f - t);
            return position;
        }
        
        private void ApplyDeferredDestination()
        {
            if (!replaceDestinationAfterJump)
                return;

            replaceDestinationAfterJump = false;

            agent.ResetPath();
            MoveToNextWaypoint();
        }

        private void CheckStuck()
        {
            float distance = Vector3.Distance(transform.position, lastProgressPosition);

            if (distance >= minProgressDistance)
            {
                lastProgressPosition = transform.position;
                stuckTimer = 0f;
                return;
            }
            
            stuckTimer += Time.deltaTime;

            if (stuckTimer >= stuckTimeout)
                HandleStuck();
        }

        private void HandleStuck()
        {
            stuckTimer = 0f;
            lastProgressPosition = transform.position;

            recoveryAttempts++;

            switch (recoveryAttempts) 
            {
                case 1:
                    Debug.LogWarning($"{name}: Recalculating path.");
                    agent.SetDestination(agent.destination);
                    break;
                case 2:
                    Debug.LogWarning($"{name}: Changing avoidance priority.");
                    agent.avoidancePriority = Random.Range(0, 100);
                    agent.SetDestination(agent.destination);
                    break;
                case 3:
                    Debug.LogWarning($"{name}: Stuck. Skipping destination.");
                    agent.ResetPath();
                    MoveToNextWaypoint();
                    break;
            }
        }
        
        private void ResetStuckDetection()
        {
            stuckTimer = 0f;
            recoveryAttempts = 0;
            lastProgressPosition = transform.position;
        }
    }
}
