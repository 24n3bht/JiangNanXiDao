using System;
using System.Collections.Generic;
using System.Text;

namespace JiangNanXiDao2
{
    internal class PlayField
    {
        public class FieldPosition
        {
            public Player ownerPlayer;
            public int FieldNo;
            public int col { get { return FieldNo % 4; } }
            public int row { get { return (FieldNo - 1) % 4; } }
        }
        public FieldPosition position;
        public HeroCard currentHero;
        public PlayField() {
            position = new FieldPosition();
            currentHero = new HeroCard();
        }

        public override string ToString()
        {
            return $"{position.FieldNo}\t{this.currentHero}";
        }
    }
}
