using System;
using System.Collections.Generic;
using System.Text;

namespace JiangNanXiDao2
{
    internal static class ToolKits
    {
        public static PlayField GetPlayFieldByNo(Player player, int fieldNo)
        {
            return player.playerField[(fieldNo - 1) / 4, (fieldNo - 1) % 4];
        }

        public static bool PassLogic(List<LogicOP>logicOPs, List<bool> results) {
            if (results.Count - logicOPs.Count != 1) return false;
            else { 
            
            }
        }
    }
}
