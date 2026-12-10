using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace csm.Client.DTO
{
    public class Runepage
    {
        public string? Name { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public int Id { get; set; }
        [JsonIgnore]
        public int PrimaryStyle { get; set; }
        [JsonIgnore]
        public int Perk1 { get; set; }
        [JsonIgnore]
        public int Perk2 { get; set; }
        [JsonIgnore]
        public int Perk3 { get; set; }
        [JsonIgnore]
        public int Perk4 { get; set; }
        [JsonIgnore]
        public int SecondaryStyle { get; set; }
        [JsonIgnore]
        public int SubPerk1 { get; set; }
        [JsonIgnore]
        public int SubPerk2 { get; set; }
        [JsonIgnore]
        public int Defense { get; set; }
        [JsonIgnore]
        public int Flex { get; set; }
        [JsonIgnore]
        public int Offense { get; set; }
        
        public bool Current { get; set; } = true;

        public int PrimaryStyleId => PrimaryStyle;

        public int SubStyleId => SecondaryStyle;

        public int[] SelectedPerkIds =>
            [Perk1, Perk2, Perk3, Perk4, SubPerk1, SubPerk2, Offense, Flex, Defense];
    }
}
