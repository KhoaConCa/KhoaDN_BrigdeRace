using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    public class BotBrain : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private Bot bot;
        [SerializeField] private BrickStackSystem stack;

        [Header("Stage 1")]
        [SerializeField] private Transform brickRootStage1;
        [SerializeField] private Transform stage1Goal;

        [Header("Stage 2")]
        [SerializeField] private Transform brickRootStage2;
        [SerializeField] private Transform stage2Goal;

        [Header("Rules")]
        [SerializeField] private int carryTarget = 6;
        [SerializeField] private float goalTimeout = 5f;

        private enum Stage { Stage1, Stage2 }
        private enum Mode { Collect, ToGoal }

        private Stage _stage = Stage.Stage1;
        private Mode _mode = Mode.Collect;

        private Transform _currentBrick;
        private float _goalTimer;

        private void Reset()
        {
            bot = GetComponent<Bot>();
            stack = GetComponent<BrickStackSystem>();
        }

        private void OnEnable()
        {
            if (!stack) stack = GetComponent<BrickStackSystem>();
            if (stack != null)
            {
                stack.OnBrickCollected += HandleCollected;
                stack.OnBrickPlaced += HandlePlaced;
            }
        }

        private void OnDisable()
        {
            if (stack != null)
            {
                stack.OnBrickCollected -= HandleCollected;
                stack.OnBrickPlaced -= HandlePlaced;
            }
        }

        private void Start()
        {
            EnterCollect(true);
        }

        private void Update()
        {
            if (_mode == Mode.ToGoal)
            {
                var goal = CurrentGoal();
                if (goal)
                {
                    if (Reached(goal))
                    {
                        if (_stage == Stage.Stage1)
                        {
                            _stage = Stage.Stage2;
                            EnterCollect(true);
                        }
                        else
                        {
                            bot.StopMove();
                        }
                        return;
                    }

                    _goalTimer += Time.deltaTime;
                    if (_goalTimer >= goalTimeout)
                    {
                        EnterCollect(true);
                        return;
                    }
                }
            }
            else
            {
                if (!IsValidBrick(_currentBrick))
                {
                    _currentBrick = PickRandomBrick(bot.CharacterColor, CurrentBrickRoot());
                    if (_currentBrick) bot.SetDestination(_currentBrick.position);
                }
            }
        }

        private void HandleCollected(Character who)
        {
            if (who != bot) return;

            if (stack.CurrentCount >= carryTarget)
            {
                EnterToGoal();
            }
            else
            {
                _currentBrick = null;
                _currentBrick = PickRandomBrick(bot.CharacterColor, CurrentBrickRoot());
                if (_currentBrick) bot.SetDestination(_currentBrick.position);
            }
        }

        private void HandlePlaced(Character who)
        {
            if (who != bot) return;

            if (_mode == Mode.ToGoal && stack.CurrentCount == 0)
            {
                EnterCollect(true);
            }
        }

        private void EnterCollect(bool pickImmediately)
        {
            _mode = Mode.Collect;
            _goalTimer = 0f;
            _currentBrick = null;

            if (pickImmediately)
            {
                _currentBrick = PickRandomBrick(bot.CharacterColor, CurrentBrickRoot());
                if (_currentBrick) bot.SetDestination(_currentBrick.position);
                else bot.StopMove();
            }
        }

        private void EnterToGoal()
        {
            _mode = Mode.ToGoal;
            _goalTimer = 0f;

            var goal = CurrentGoal();
            if (goal) bot.SetDestination(goal.position);
        }

        private Transform CurrentBrickRoot() =>
            _stage == Stage.Stage1 ? brickRootStage1 : brickRootStage2;

        private Transform CurrentGoal() =>
            _stage == Stage.Stage1 ? stage1Goal : stage2Goal;

        private bool Reached(Transform t)
        {
            if (!t || bot == null || bot.agent == null) return false;

            var ag = bot.agent;
            if (ag.hasPath && !ag.pathPending)
            {
                var remain = ag.remainingDistance;
                if (!float.IsInfinity(remain) && remain <= ag.stoppingDistance + 0.05f)
                    return true;
            }
            return false;
        }

        private bool IsValidBrick(Transform tr)
        {
            if (!tr || !tr.gameObject.activeInHierarchy) return false;

            var brick = tr.GetComponent<Brick>();
            if (!brick) return false;

            if (brick.ObjectColor != bot.CharacterColor) return false;

            if (tr.TryGetComponent<Collider>(out var col) && !col.enabled) return false;

            return true;
        }

        private Transform PickRandomBrick(EColor color, Transform root)
        {
            Brick[] bricks = root ? root.GetComponentsInChildren<Brick>(true) : FindObjectsOfType<Brick>();
            List<Transform> candidates = new();

            foreach (var b in bricks)
            {
                if (!b.gameObject.activeInHierarchy) continue;
                if (b.ObjectColor != color) continue;

                if (b.TryGetComponent<Collider>(out var col) && !col.enabled) continue;

                candidates.Add(b.transform);
            }

            if (candidates.Count == 0) return null;
            int idx = Random.Range(0, candidates.Count);
            return candidates[idx];
        }
    }
}
