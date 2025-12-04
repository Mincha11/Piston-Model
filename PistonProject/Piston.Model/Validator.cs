using System;

namespace Piston.Model
{
    /// <summary>
   
    /// </summary>
    public static class Validator
    {
        /// <summary>
       
        /// </summary>
        /// <param name="parameter">Параметр с границами.</param>
        /// <param name="value">Проверяемое значение.</param>
        /// <returns>True если значение в пределах.</returns>
        public static bool ValidateParameter(Parameter<float> parameter, float value)
        {
            return (value >= parameter.MinValue) && (value <= parameter.MaxValue);
        }

        /// <summary>
        
        /// </summary>
        public static bool CheckDGreaterThand(float D, float d)
        {
            return D > d;
        }

        /// <summary>
        
        /// </summary>
        public static bool CheckHEquals2h(float H, float h)
        {
            float tolerance = 0.001f;
            return Math.Abs(H - 2 * h) < tolerance;
        }
    }
}