using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

namespace BridgeRace
{
    public class GameManager : Singleton<GameManager>
    {
        #region - Fields -

        [Header("Stage Manager")]
        [SerializeField] private MapGenerator mapStart;
        [SerializeField] private MapGenerator mapMid;
        [SerializeField] private TMP_Text brickCounter;
        [SerializeField] private BrickStackSystem stackSystem;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private Transform firstBotTransform;
        [SerializeField] private Transform secondBotTransform;
        [SerializeField] private Transform thirdBotTransform;
        [SerializeField] private Character player;
        [SerializeField] private Character firstBot;
        [SerializeField] private Character secondBot;
        [SerializeField] private Character thirdBot;

        public int brickOfPlayer;

        #endregion

        #region - Methods -

        private void Start()
        {
            Init();
        }

        public void SetScore()
        {
            brickCounter.text = brickOfPlayer.ToString();
        }

        public void Init()
        {
            Time.timeScale = 0f;
            if (mapStart) mapStart.InitAndSpawnAll();
            if (mapMid)   mapMid.InitFreePositions();
        }

        private void ResetActor(Character actor, Transform spawnPoint)
        {
            if (!actor || !spawnPoint) return;

            // vị trí & hướng
            var t = actor.transform;
            t.position = spawnPoint.position;
            t.rotation = spawnPoint.rotation;

            // dừng động lực học (nếu có Rigidbody – CharacterMotor dùng rb) :contentReference[oaicite:1]{index=1}
            if (t.TryGetComponent<Rigidbody>(out var rb))
            {
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            // dừng NavMeshAgent (nếu là bot)
            if (t.TryGetComponent<NavMeshAgent>(out var agent))
            {
                agent.ResetPath();
                agent.velocity = Vector3.zero;
                agent.isStopped = false;
            }

            // trả trạng thái mặc định (màu, pause…) :contentReference[oaicite:2]{index=2}
            actor.ResetToDefault();
        }

        private void ResetActors()
        {
            ResetActor(player,       playerTransform);
            ResetActor(firstBot,     firstBotTransform);
            ResetActor(secondBot,    secondBotTransform);
            ResetActor(thirdBot,     thirdBotTransform);
        }

        public void RetryLevel()
        {
            Time.timeScale = 1f;

            // xóa stack & điểm
            stackSystem.ClearAllBricks();
            brickOfPlayer = 0;
            SetScore();

            // reset map
            if (mapStart) mapStart.ResetStage(spawnInitial: true);
            if (mapMid)   mapMid.ResetStage(spawnInitial: false);

            // reset nhân vật
            ResetActors();

            UIManager.Ins.OpenUI<GamePlay>();
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;

            stackSystem.ClearAllBricks();
            brickOfPlayer = 0;
            SetScore();

            if (mapStart) mapStart.ResetStage(spawnInitial: false);
            if (mapMid)   mapMid.ResetStage(spawnInitial: false);

            ResetActors();

            UIManager.Ins.OpenUI<MianMenu>();
        }

        #endregion
    }
}
