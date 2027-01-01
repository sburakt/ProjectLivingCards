using System;
using System.Collections.Generic;
using TCG.Model.Enums;

namespace TCG.Model.Core
{
    public class InputRequest
    {
        public static InputRequest GameOver { get; } = new InputRequest();

        public int RequestId { get; }
        public InputRequestType Type { get; }
        public int? SideIndex { get; }
        public string DisplayMessage { get; }
        public IReadOnlyList<PlayerMove> LegalMoves { get; }

        internal InputRequest(int requestId, int sideIndex, string displayMessage, IReadOnlyList<PlayerMove> legalMoves)
        {
            RequestId = requestId;
            Type = InputRequestType.SelectMove;
            SideIndex = sideIndex;
            DisplayMessage = displayMessage;
            LegalMoves = legalMoves;
        }

        private InputRequest()
        {
            Type = InputRequestType.GameOver;
            DisplayMessage = "Match over";
            LegalMoves = Array.Empty<PlayerMove>();
        }
    }
}
