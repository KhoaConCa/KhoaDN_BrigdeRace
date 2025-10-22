using UnityEngine;
using UnityEngine.AI;

namespace BridgeRace
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class Bot : Character
    {
        [Header("Spawn")]
        [SerializeField] private Transform spawnPoint;

        [Header("Config (team color)")]
        [SerializeField] private GameSystemConfig config;

        [Header("Nav")]
        public NavMeshAgent agent;

        private void Awake()
        {
            // Đặt màu đội & áp lên renderer (Character.Initialize)
            //if (config != null) CharacterColor = config.secondTeamColor;
            Initialize();

            if (!agent) agent = GetComponent<NavMeshAgent>();

            // Warp vào NavMesh tại spawn
            Vector3 pos = spawnPoint ? spawnPoint.position : transform.position;
            Quaternion rot = spawnPoint ? spawnPoint.rotation : transform.rotation;

            if (agent && agent.enabled)
            {
                if (NavMesh.SamplePosition(pos, out var hit, 2f, NavMesh.AllAreas))
                    agent.Warp(hit.position);
                else
                    transform.position = pos;

                transform.rotation = rot;

                agent.ResetPath();
                agent.isStopped = false;
                agent.velocity = Vector3.zero;
            }
        }

        public bool SetDestination(Vector3 worldPos)
        {
            if (!agent) agent = GetComponent<NavMeshAgent>();
            if (!agent) return false;

            worldPos.y = transform.position.y; // giữ Y
            if (NavMesh.SamplePosition(worldPos, out var hit, 1.5f, NavMesh.AllAreas))
            {
                agent.isStopped = false;
                agent.SetDestination(hit.position);
                return true;
            }
            return false;
        }

        public void StopMove()
        {
            if (!agent) return;
            agent.ResetPath();
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }

        public override void ResetToDefault()
        {
            base.ResetToDefault();

            if (!agent) return;

            if (spawnPoint)
            {
                if (NavMesh.SamplePosition(spawnPoint.position, out var hit, 2f, NavMesh.AllAreas))
                    agent.Warp(hit.position);
                else
                    transform.position = spawnPoint.position;

                transform.rotation = spawnPoint.rotation;
            }

            agent.ResetPath();
            agent.isStopped = false;
            agent.velocity = Vector3.zero;
        }
    }
}
