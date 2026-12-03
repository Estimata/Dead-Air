using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public enum EnemyMode
    {
        Roaming,
        AlwaysChase
    }

    public EnemyMode _currentMode = EnemyMode.Roaming;

    [SerializeField] private Rigidbody2D _body;

    private Transform _target;
    private float _roamSpeed = 1.5f;
    private float _chaseSpeed = 3.5f;
    private float _detectionRange = 8f;
    private float _loseRange = 14f;
    private float _roamChangeMin = 1.5f;
    private float _roamChangeMax = 3.5f;
    private float _driftToPlayer = 0.35f;
    private float _idleChance = 0.15f;
    private Vector2 _roamDir;
    private float _roamTimer;
    private bool _isChasing;

    void Update()
    {
        if (GameState.CurrentState != GameState.State.Playing) return;

        if (_currentMode == EnemyMode.AlwaysChase)
        {
            _isChasing = true;
            return;
        }

        float distance = Vector2.Distance(transform.position, _target.position);

        if (!_isChasing && distance <= _detectionRange) _isChasing = true;
        else if (_isChasing && distance >= _loseRange)
        {
            _isChasing = false;
            PickNewRoamDirection();
        }

        if (!_isChasing)
        {
            _roamTimer -= Time.deltaTime;
            if (_roamTimer <= 0f) PickNewRoamDirection();
        }
    }

    void FixedUpdate()
    {
        if (GameState.CurrentState != GameState.State.Playing) return;

        Vector2 velocity = Vector2.zero;
        if (_isChasing)
        {
            Vector2 direction = ((Vector2)_target.position - _body.position).normalized;
            velocity = direction * _chaseSpeed * Time.fixedDeltaTime;
            _body.MovePosition(_body.position + velocity);
        }
        else
        {
            velocity = _roamDir * _roamSpeed * Time.fixedDeltaTime;
            _body.MovePosition(_body.position + velocity);
        }
    }

    public void SetTarget(Transform target) => _target = target;

    void PickNewRoamDirection()
    {
        _roamTimer = Random.Range(_roamChangeMin, _roamChangeMax);

        if (Random.value < _idleChance)
        {
            _roamDir = Vector2.zero;
            return;
        }

        Vector2 randomDir = Random.insideUnitCircle.normalized;

        Vector2 toPlayer = ((Vector2)_target.position - _body.position).normalized;
        _roamDir = Vector2.Lerp(randomDir, toPlayer, _driftToPlayer).normalized;
    }

    public void SetEnemyMode(EnemyMode newMode) {
        // if (newMode == EnemyMode.AlwaysChase) _chaseSpeed = 1.5f;
        // if (newMode == EnemyMode.Roaming) _chaseSpeed = 3.5f;
        _currentMode = newMode;

    }
    void OnTriggerStay2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (collision.TryGetComponent<ToxicityController>(out var toxicityController))
        {
            toxicityController.IncreaseToxinLevel(100.0f);
        }
    }

    private void OnGameStateChanged(GameState.State newState) {
        if (newState == GameState.State.Win || newState == GameState.State.Lose)
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable() {
        GameState.StateChanged += OnGameStateChanged;
    }

    private void OnDisable() {
        GameState.StateChanged -= OnGameStateChanged;
    }
}