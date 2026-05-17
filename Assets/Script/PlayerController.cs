using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { private set; get; }
    [SerializeField] private float rayDistance = 50f;
    [SerializeField] private LayerMask interactableLayerMask;

    [Header("Look Settings")] [SerializeField]
    private float mouseSensitivity = 15f;

    private InputSystem_Actions _actions;
    private Interactable _currentItem;
    private Vector2 _lookInput;
    private float _xRotation = 0f;
    private float _yRotation = 0f;

    [SerializeField] private Transform TargetDieTransform;
    private Camera _camera;

    [Header("Hareket Ayarları")] public float acceleration = 15f;
    public float rotateAcceleration = 300f;
    private float currentSpeed = 0f;
    private float currentRotateSpeed = 0f;

    [SerializeField] private float actionCooldown = 0.15f;
    private float _lastActionTime = 0f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        _actions = new InputSystem_Actions();
        _camera = GetComponent<Camera>();
        Cursor.lockState = CursorLockMode.Locked;
        if (interactableLayerMask == 0) interactableLayerMask = LayerMask.GetMask("Interactable");
    }

    private void OnEnable()
    {
        _actions.Enable();
        _actions.Player.Interact.performed += OnInteract;
        _actions.Player.Look.performed += OnLookPerformed;
        _actions.Player.Drop.performed += OnDrop;
        _actions.Player.Look.canceled += OnLookCanceled;
    }

    private void OnDisable()
    {
        _actions.Player.Interact.performed -= OnInteract;
        _actions.Player.Drop.performed -= OnDrop;
        _actions.Player.Look.performed -= OnLookPerformed;
        _actions.Player.Look.canceled -= OnLookCanceled;


        _actions.Disable();
    }

    private void Start()
    {
        Cursor.visible = true;
    }

    private void Update()
    {
        if (_lookInput != Vector2.zero) Look();
    }

    private void OnLookPerformed(InputAction.CallbackContext context)
    {
        _lookInput = context.ReadValue<Vector2>();
    }

    private void OnLookCanceled(InputAction.CallbackContext context)
    {
        _lookInput = Vector2.zero;
    }

    private void Look()
    {
        float mouseX = _lookInput.x * mouseSensitivity * Time.deltaTime;
        float mouseY = _lookInput.y * mouseSensitivity * Time.deltaTime;
        _xRotation -= mouseY;
        _yRotation += mouseX;
        _xRotation = Mathf.Clamp(_xRotation, -45f, 75f);
        _yRotation = Mathf.Clamp(_yRotation, -45f, 45f);
        transform.localRotation = Quaternion.Euler(_xRotation, _yRotation, 0f);
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (Time.time - _lastActionTime < actionCooldown) return;
        _lastActionTime = Time.time;

        if (_camera == null) return;
        Vector3 center = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f);
        var ray = _camera.ScreenPointToRay(center);

        if (_currentItem == null)
        {
            if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, interactableLayerMask))
            {
                if (hit.collider.TryGetComponent(out Stamp stamp))
                {
                    stamp.Interact();
                    return;
                }

                if (hit.collider.TryGetComponent(out Interactable interactable) && interactable is not Gun)
                {
                    // DÜZELTME: Eğer tıklanan obje masaya dönme sürecindeyse, eline almayı tamamen blokla
                    if (interactable is GrabbableItem grabbable && grabbable.IsTransitioning) return;

                    _currentItem = interactable;
                    _currentItem.Interact();
                }
            }
        }
        else
        {
            // DÜZELTME: Elimdeki eşya hala kameraya doğru gelme sürecindeyse etkileşimleri (mühür vurma vs.) engelle
            if (_currentItem is GrabbableItem heldGrabbable && heldGrabbable.IsTransitioning) return;

            if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, interactableLayerMask))
            {
                if (_currentItem is Passport passport && hit.collider.TryGetComponent(out Stamp stamp))
                {
                    passport.Stamp(stamp.Approval);
                    stamp.Interact();
                }
                else if (_currentItem is Cupboard cupboard && hit.collider.TryGetComponent(out Gun gun))
                {
                    if (cupboard.gameObject.name == "Cube.021") gun.Interact();
                }
            }
        }
    }

    private void OnDrop(InputAction.CallbackContext context)
    {
        if (Time.time - _lastActionTime < actionCooldown) return;
        _lastActionTime = Time.time;

        DropCurrentItem();
    }

    public void DropCurrentItem()
    {
        if (_currentItem != null)
        {
            // DÜZELTME: Eğer elimdeki eşya hala animasyondaysa bırakma komutunu ve referans sıfırlamayı engelle
            if (_currentItem is GrabbableItem grabbable && grabbable.IsTransitioning) return;

            _currentItem.Drop();
            _currentItem = null;
        }
    }

    public void Die()
    {
        _actions.Player.Disable();
        StartCoroutine(MoveToDie());
    }

    private IEnumerator MoveToDie()
    {
        currentSpeed = 0f;
        currentRotateSpeed = 0f;
        while (Vector3.Distance(transform.position, TargetDieTransform.position) > 0.01f ||
               Quaternion.Angle(transform.rotation, TargetDieTransform.rotation) > 0.1f)
        {
            currentSpeed += acceleration * Time.deltaTime;
            currentRotateSpeed += rotateAcceleration * Time.deltaTime;
            transform.position = Vector3.MoveTowards(
                transform.position,
                TargetDieTransform.position,
                currentSpeed * Time.deltaTime
            );
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                TargetDieTransform.rotation,
                currentRotateSpeed * Time.deltaTime
            );
            yield return null;
        }

        transform.position = TargetDieTransform.position;
        transform.rotation = TargetDieTransform.rotation;
        Debug.Log("Ölme hareketi ivmeli ve pürüzsüz şekilde tamamlandı.");
    }
}