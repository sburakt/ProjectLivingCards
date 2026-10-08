using System.Collections.Generic;
using TCG.Model.Enums;

namespace TCG.Model.Core
{
    public class InputRequest
    {
        public InputRequestType Type;
        public string DisplayMessage;
        public List<PlayerMove> LegalMoves;
    }
    
    

    public class PlayerInput
    {
        public int OptionIndex { get; }
    
        public PlayerInput(int optionIndex)
        {
            OptionIndex = optionIndex;
        }
    }
}