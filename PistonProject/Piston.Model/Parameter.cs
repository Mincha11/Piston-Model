using System;

namespace Piston.Model
{
    /// <summary>
    
     ///</summary>
     <typeparam name="T">Тип параметра.</typeparam>
    public class Parameter<T> where T : IComparable<T>
    {
        /// <summary>
         
        /// </summary>
         <param name="min">Минимальное значение.</param>
         <param name="value">Текущее значение.</param>
         <param name="max">Максимальное значение.</param>
        public Parameter(T min, T value, T max)
        {
            MinValue = min;
            Value = value;
            MaxValue = max;
        }

        /// <summary>
        
        /// </summary>
        public T MinValue { get; set; }

        /// <summary>
        
        /// </summary>
        public T MaxValue { get; set; }

        /// <summary>
        
        /// </summary>
        public T Value { get; set; }
    }
}