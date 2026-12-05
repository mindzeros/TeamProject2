namespace KDH.Scripts.Systems.Data
{
    public class PlayerData
    {
        public class PlayerStatus
        {
            public float currentHunger = 10f;
            public float currentThirst = 5f;
            public bool isDead = false;
        }

        public PlayerStatus player = new PlayerStatus();
        public PlayerStatus sister = new PlayerStatus();
    }
}
