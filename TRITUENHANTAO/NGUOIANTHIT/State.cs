using System;
using System.Collections.Generic;

namespace TRITUENHANTAO.NGUOIANTHIT
{
    public class State
    {
        public int MLeft, CLeft;
        public int MRight, CRight;
        public string BoatSide; // "Left" hoặc "Right"

        public State(int mLeft, int cLeft, int mRight, int cRight, string boat)
        {
            MLeft = mLeft;
            CLeft = cLeft;
            MRight = mRight;
            CRight = cRight;
            BoatSide = boat;
        }

        public bool IsGoal()
        {
            return MLeft == 0 && CLeft == 0;
        }

        public bool IsValid()
        {
            if (MLeft < 0 || CLeft < 0 || MRight < 0 || CRight < 0)
                return false;

            if (MLeft > 0 && MLeft < CLeft)
                return false;

            if (MRight > 0 && MRight < CRight)
                return false;

            return true;
        }

        public override bool Equals(object obj)
        {
            var s = obj as State;
            if (s == null) return false;

            return MLeft == s.MLeft &&
                   CLeft == s.CLeft &&
                   MRight == s.MRight &&
                   CRight == s.CRight &&
                   BoatSide == s.BoatSide;
        }

        public override int GetHashCode()
        {
            return (MLeft, CLeft, MRight, CRight, BoatSide).GetHashCode();
        }

        public override string ToString()
        {
            return $"Left({MLeft},{CLeft}) - Right({MRight},{CRight}) - Boat:{BoatSide}";
        }
    }
}