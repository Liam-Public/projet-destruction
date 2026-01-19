using System;
// ReSharper disable InconsistentNaming

namespace Utils
{
    [Serializable]
    public class WorldHeader
    {
        public string world_name = "Default World";
        public string creation_date = DateTime.Now.ToString("dd-MM-yyyy");
        public int time_played;
        public bool is_generated;
        public int world_dimension = 100;
    }
}
