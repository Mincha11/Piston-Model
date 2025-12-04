using System;

namespace Piston.Model
{
    /// <summary>
    
    /// </summary>
    public static class Constants
    {
        
        public const float MIN_D = 50.0f;
        public const float MAX_D = 200.0f;
        public const float DEFAULT_D = 100.0f;

        
        public const float MIN_d = 20.0f;
        public const float MAX_d = 100.0f;
        public const float DEFAULT_d = 50.0f;

       
        public const float MIN_H = 30.0f;
        public const float MAX_H = 150.0f;
        public const float DEFAULT_H = 80.0f;

        
        public const float MIN_h = 15.0f;
        public const float MAX_h = 75.0f;
        public const float DEFAULT_h = 40.0f;

       
        public const string ERROR_D_GREATER_d = "D должен быть больше d (D > d)";
        public const string ERROR_H_EQUALS_2h = "H должна быть равна 2*h (H = 2h)";
        public const string ERROR_RANGE = "Значение вне допустимого диапазона";
    }
}