using UnityEngine;
using System;
using TMPro;

public class NotificationController : MonoBehaviour
{
    public event Action NotificationClosed;

    [SerializeField] private TMP_Text _notificationText;
    private float _notificationDuration = 10f;
    private float _notificationTimer = 0f;

    void Update()
    {
        if (_notificationTimer > 0f)
        {
            _notificationTimer -= Time.deltaTime;
            if (_notificationTimer <= 0f)
            {
                NotificationClosed?.Invoke();
                Destroy(gameObject);
            }
        }
    }

    public void ShowNotification(string message)
    {
        _notificationText.text = message;
        _notificationTimer = _notificationDuration;
    }
        
}
