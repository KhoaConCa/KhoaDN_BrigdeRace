using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BridgeRace
{
    [CreateAssetMenu(menuName = "BridgeRace/Game Config", fileName = "GameSystemConfig")]
    public class GameSystemConfig : ScriptableObject
    {
        [Header("Movement")]
        public float speed;
        public float turnSpeed;
        public float acceleration;

        [Header("Team Color Setup")]
        public EColor firstTeamColor;
        public EColor secondTeamColor;
        public EColor thirdTeamColor;
        public EColor fourthTeamColor;

#if UNITY_EDITOR
        private void OnValidate()
        {
            var all = new[] { firstTeamColor, secondTeamColor, thirdTeamColor, fourthTeamColor };
            var used = new HashSet<EColor>();

            var allEnumValues = (EColor[])System.Enum.GetValues(typeof(EColor));
            if (allEnumValues.Length < 4)
            {
                Debug.LogError($"[GameSystemConfig] EColor chỉ có {allEnumValues.Length} giá trị, cần >= 4 để không trùng.");
                return;
            }

            bool changed = false;
            for (int i = 0; i < all.Length; i++)
            {
                if (!used.Add(all[i]))
                {
                    foreach (var c in allEnumValues)
                    {
                        if (!used.Contains(c))
                        {
                            all[i] = c;
                            used.Add(c);
                            changed = true;
                            break;
                        }
                    }
                }
            }

            if (changed)
            {
                firstTeamColor = all[0];
                secondTeamColor = all[1];
                thirdTeamColor = all[2];
                fourthTeamColor = all[3];
                Debug.LogWarning("[GameSystemConfig] Phát hiện màu trùng, đã tự động đổi sang màu chưa dùng.");
            }
        }
#endif
    }
}
