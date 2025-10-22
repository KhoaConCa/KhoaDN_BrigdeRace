using UnityEngine;

namespace BridgeRace
{
    public class Player : Character
    {
        [SerializeField] private GameSystemConfig config;

        private void Awake()
        {
            CharacterColor = config.firstTeamColor;
            base.Initialize();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                //base.ResetToDefault();
            }
        }
    }
}