using UnityEngine;

namespace CatHeroTrial.UI
{
    [CreateAssetMenu(menuName = "CatHero/Battle UI Prefab Reference")]
    public sealed class BattleUiPrefabReference : ScriptableObject
    {
        public GameObject prefab;
        public GameObject mobilePrefab;
    }
}