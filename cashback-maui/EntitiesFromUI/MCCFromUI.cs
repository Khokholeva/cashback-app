using System;
using System.Collections.Generic;
using System.Text;
using cashback_domain.Entities;

namespace cashback_maui.EntitiesFromUI
{
    public class MCCFromUI : IMCCEntity
    {
        public MCCFromUI(string name, int? id)
        {
            Name = name;
            Id = id;
        }

        public string Name { get; }

        public int? Id { get; }
    }
}
