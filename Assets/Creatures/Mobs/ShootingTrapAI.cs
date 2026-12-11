using Assets.Script;
using UnityEngine;

namespace Assets.Creatures.Mobs
{
    internal class ShootingTrapAI : MonoBehaviour
    {
        [Header("Vision")]
        [SerializeField] public LayerCheck _vision;

        [Header("Group Settings")]
        [Tooltip("Если true - стреляет сам. Если false - ждет команды от TotemGroup.")]
        [SerializeField] private bool _isIndependent = true;

        [Header("Melee (Ближний бой)")]
        [SerializeField] private CheckCircleOverlap _meleeAttack;
        [SerializeField] private LayerCheck _meleeCanAttack;
        [SerializeField] private float _meleeCooldownTime = 1.5f; 

        [Header("Range (Дальний бой)")]
        [SerializeField] private SpawnComponent _rangeAttack;
        [SerializeField] private float _rangeCooldownTime = 2f;

        [Tooltip("Если задан - используется вместо своего зрения (для сборных тотемов)")]
        [SerializeField] public LayerCheck _sharedVision;

        [SerializeField] private Cooldown _cooldown;

        private Animator _animator;
        private static readonly int Melee = Animator.StringToHash("melee");
        private static readonly int Range = Animator.StringToHash("range");

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        private void Update()
        {
            if (!_isIndependent) return; 

            if (CanSeePlayer())
            {
                Debug.Log("<color=green>1. Я вижу игрока!</color>");

                if (_meleeCanAttack != null && _meleeAttack != null && _meleeCanAttack.IsTouchingLayer)
                {
                    if (_cooldown != null && _cooldown.IsReady())
                    {
                        Debug.Log("<color=yellow>2. Бью в ближнем бою!</color>");
                        MeleeAttack();
                        _cooldown.ResetCooldown(_meleeCooldownTime);
                    }
                    return;
                }
                else
                {
                    if (_cooldown != null && _cooldown.IsReady())
                    {
                        Debug.Log("<color=cyan>3. Стреляю издалека!</color>");
                        RangeAttack();
                        _cooldown.ResetCooldown(_rangeCooldownTime);
                    }
                }
            }
        }
        public bool CanSeePlayer()
        {
            
            if (_vision != null && _vision.IsTouchingLayer) return true;

            if (_sharedVision != null && _sharedVision.IsTouchingLayer) return true;

            return false;
        }

        private void MeleeAttack()
        {
            if (_animator != null) _animator.SetTrigger(Melee);
        }

        private void RangeAttack()
        {
            if (_animator != null) _animator.SetTrigger(Range);
        }

        public void OnMeleeAttack()
        {
            if (_meleeAttack != null) _meleeAttack.Check();
        }

        public void OnRangeAttack()
        {
            if (_rangeAttack != null) _rangeAttack.Spawn();
        }


        public void ForceShoot()
        {
            if (!CanSeePlayer())
            {
                Debug.Log($"[{name}] ForceShoot: не вижу игрока");
                return;
            }

            if (_meleeCanAttack != null && _meleeCanAttack.IsTouchingLayer) return;

            Debug.Log($"[{name}] ForceShoot: ВЫСТРЕЛ");
            RangeAttack();
        }
    }
}