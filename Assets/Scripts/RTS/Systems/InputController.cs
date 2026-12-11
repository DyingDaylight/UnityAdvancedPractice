using System.Collections.Generic;
using RTS.Units;
using RTS.Visualization;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RTS.Systems
{
    public class InputController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera inputCamera;
        [SerializeField] private UnitRegistry unitRegistry;
        [SerializeField] private SelectionBox selectionBox;
        [SerializeField] private SelectionManager selectionManager;
        [SerializeField] private CombatController combatController;
        [SerializeField] private MovementController movementController;
        [SerializeField] private PathVisualizationSystem pathVisualizationSystem;

        [Header("Settings")]
        [SerializeField, Min(0f)] private float dragThreshold = 10f;
        [SerializeField] private LayerMask groundLayer;
        
        [Header("Cursors")]
        [SerializeField] private Texture2D attackCursor;
        [SerializeField] private Vector2 attackCursorHotspot;

        private Vector2 selectionStartPosition;
        private bool isAttackCursorActive;
        private bool isSelecting;
        private bool isDragging;
        
        
        private void OnEnable()
        {
            selectionManager.SelectionChanged += HandleSelectionChanged;
        }

        private void OnDisable()
        {
            selectionManager.SelectionChanged -= HandleSelectionChanged;
            
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            isAttackCursorActive = false;
            
            isSelecting = false;
            isDragging = false;
            
            if (selectionBox != null)
                selectionBox.Hide();
        }
        
        private void Start()
        {
            selectionBox.Hide();
        }

        private void Update()
        {
            if (Mouse.current == null)
                return;

            HandleSelectionInput();
            UpdateCursor();
            
            if (isSelecting)
                return;
            
            HandleCommandInput();
            UpdatePathPreview();
        }

        private void HandleSelectionInput()
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
                BeginSelection();
            
            if (!isSelecting)
                return;
            
            if (Mouse.current.leftButton.IsPressed())
                UpdateSelection();
            
            if (Mouse.current.leftButton.wasReleasedThisFrame)
                FinishSelection();
        }

        private void HandleCommandInput()
        {
            if (Mouse.current.rightButton.wasPressedThisFrame)
                IssueCommand();
        }

        private void BeginSelection()
        {
            selectionStartPosition = Mouse.current.position.ReadValue();
            
            isSelecting = true;
            isDragging = false;
            
            pathVisualizationSystem.ClearPreview();
        }

        private void UpdateSelection()
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();

            if (!isDragging && HasExceededDragThreshold(mousePosition))
            {
                isDragging = true;
                selectionBox.Show();
            }
            
            if (isDragging)
                selectionBox.UpdateBounds(selectionStartPosition, mousePosition);
        }

        private void FinishSelection()
        {
            if (isDragging)
            {
                selectionBox.Hide();
                SelectUnitsInBox();
            }
            else
            {
                SelectUnit();
            }
            
            isSelecting = false;
            isDragging = false;
        }

        private bool HasExceededDragThreshold(Vector2 mousePosition)
        {
            return Vector2.Distance(selectionStartPosition, mousePosition) > dragThreshold;
        }
        
        private void UpdatePathPreview()
        {
            if (selectionManager.SelectedUnits.Count == 0)
            {
                pathVisualizationSystem.ClearPreview();
                return;
            }
        
            if (!TryGetGroundPoint(out Vector3 target))
            {
                pathVisualizationSystem.ClearPreview();
                return;
            }
            
            pathVisualizationSystem.ShowPreview(target, IsShiftPressed());
        }
        
        private void SelectUnit()
        {
            if (!TryGetUnitUnderCursor(out Unit unit))
            {
                selectionManager.ClearSelection();
                return;
            }
            
            if (IsShiftPressed())
                selectionManager.ToggleSelection(unit);
            else
                selectionManager.ReplaceSelection(unit);
        }
        
        private void SelectUnitsInBox()
        {
            Rect selectionRect = CalculateSelectionRect();
            
            List<Unit> unitsInBox = GetUnitsInRect(selectionRect);
            
            if (IsShiftPressed())
                selectionManager.AddToSelection(unitsInBox);
            else
                selectionManager.ReplaceSelection(unitsInBox);
        }

        private void HandleSelectionChanged()
        {
            pathVisualizationSystem.ClearPreview();
        }

        private void IssueCommand()
        {
            if (selectionManager.SelectedUnits.Count == 0)
                return;

            if (TryGetAttackTargetUnderCursor(out CombatTarget target))
            {
                IssueAttackCommand(target);
                return;
            }
            
            IssueMovementCommand();
        }
        
        private void IssueMovementCommand()
        {
            if (!TryGetGroundPoint(out Vector3 target))
                return;

            bool success = movementController.TryMoveUnits(
                selectionManager.SelectedUnits, target, IsShiftPressed());
            
            if (!success)
                Debug.Log("Invalid formation destination");
        }

        private void IssueAttackCommand(CombatTarget target)
        {
            combatController.AttackTarget(selectionManager.SelectedUnits, target);
        }
        
        private bool IsShiftPressed()
        {
            return Keyboard.current != null &&
                   (Keyboard.current.leftShiftKey.isPressed ||
                    Keyboard.current.rightShiftKey.isPressed);
        }
        
        private Ray GetMouseRay()
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            return inputCamera.ScreenPointToRay(mousePosition);
        }
        
        private bool TryGetGroundPoint(out Vector3 point)
        {
            Ray ray = GetMouseRay();

            if (Physics.Raycast(ray, out RaycastHit hit,Mathf.Infinity, groundLayer))
            {
                point = hit.point;
                return true;
            }

            point = default;
            return false;
        }

        private bool TryGetAttackTargetUnderCursor(out CombatTarget target)
        {
            target = default;
            
            Ray ray = GetMouseRay();
            
            if (!Physics.Raycast(ray, out RaycastHit hit))
                return false;
            
            if (!hit.collider.TryGetComponent<IDamageable>(out var damageable))
                return false;
            
            if (!damageable.IsAlive)
                return false;
            
            if (hit.collider.TryGetComponent<ITeamMember>(out var teamMember) &&
                teamMember.Team == Team.Player)
                return false;
            
            target = new CombatTarget(hit.collider.gameObject.name, damageable, hit.collider.transform);

            return true;
        }
        
        private bool TryGetUnitUnderCursor(out Unit unit)
        {
            Ray ray = GetMouseRay();

            unit = null;

            if (!Physics.Raycast(ray, out RaycastHit hit))
                return false;

            return hit.collider.TryGetComponent(out unit);
        }
        
        private Rect CalculateSelectionRect()
        {
            Vector2 endMousePos = Mouse.current.position.ReadValue();

            Vector2 min = Vector2.Min(selectionStartPosition, endMousePos);
            Vector2 max = Vector2.Max(selectionStartPosition, endMousePos);

            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }
        
        private List<Unit> GetUnitsInRect(Rect selectionRect)
        {
            List<Unit> unitsInRect = new();
            
            foreach (Unit unit in unitRegistry.Units)
            {
                Vector3 screenPosition = inputCamera.WorldToScreenPoint(unit.transform.position);
                
                if (screenPosition.z <= 0)
                    continue;
                
                if (selectionRect.Contains((Vector2)screenPosition))
                    unitsInRect.Add(unit);
            }
            
            return unitsInRect;
        }

        private void UpdateCursor()
        {
            bool canAttack = !isSelecting 
                             && selectionManager.SelectedUnits.Count > 0
                             && TryGetAttackTargetUnderCursor(out _);
            
            if (isAttackCursorActive == canAttack)
                return;

            isAttackCursorActive = canAttack;
            
            Cursor.SetCursor(
                canAttack ? attackCursor : null,
                canAttack ? attackCursorHotspot : Vector2.zero,
                CursorMode.Auto);
        }
    }
}
