using Unity.Netcode;
using UnityEngine;

public class NetworkPlayerSync : NetworkBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 720f;
    [SerializeField] private float interpolationSpeed = 10f;

    private Vector3 _lastReceivedPosition;
    private Quaternion _lastReceivedRotation;
    private CharacterController _controller;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        _lastReceivedPosition = transform.position;
        _lastReceivedRotation = transform.rotation;
    }

    private void Update()
    {
        ProcessInput();

        if (!IsOwner)
        {
            InterpolateRemotePlayer();
        }
    }

    private void ProcessInput()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(h, 0, v).normalized;

        if (direction.magnitude > 0.1f)
        {
            _controller.Move(direction * moveSpeed * Time.deltaTime);

            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, targetRotation,
                rotationSpeed * Time.deltaTime
            );

            SendPositionClientRpc(transform.position, transform.rotation);
        }
    }

    [ClientRpc]
    private void SendPositionClientRpc(Vector3 position, Quaternion rotation)
    {
        if (IsOwner) return;

        _lastReceivedPosition = position;
        _lastReceivedRotation = rotation;
    }

    private void InterpolateRemotePlayer()
    {
        transform.position = Vector3.Lerp(
            transform.position,
            _lastReceivedPosition,
            interpolationSpeed * Time.deltaTime
        );

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            _lastReceivedRotation,
            interpolationSpeed * Time.deltaTime
        );
    }
}
