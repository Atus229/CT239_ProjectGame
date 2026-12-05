using System;
using System.Collections.Generic;

namespace _Project.Scripts.Data
{
    [Serializable]
    public sealed class PlayerData
    {
        public int currentDayIndex;
        public int playerGold;
		public int totalReputationStars;
        public List<int> unlockedUpgradeIDs;
        public List<Player_Upgrade> playerUpgrades;
        
        public List<Player_DayHistory> daysHistory;
    }
}
