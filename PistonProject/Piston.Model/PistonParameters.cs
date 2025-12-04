using System;

namespace Piston.Model
{
    /// <summary>
    .
    /// </summary>
    public class PistonParameters
    {
        // Приватные поля
        private Parameter<float> _parameterD;
        private Parameter<float> _parameterd;
        private Parameter<float> _parameterH;
        private Parameter<float> _parameterh;

        /// <summary>
        
        /// </summary>
        public PistonParameters()
        {
            _parameterD = new Parameter<float>(
                Constants.MIN_D,
                Constants.DEFAULT_D,
                Constants.MAX_D
            );

            _parameterd = new Parameter<float>(
                Constants.MIN_d,
                Constants.DEFAULT_d,
                Constants.MAX_d
            );

            _parameterH = new Parameter<float>(
                Constants.MIN_H,
                Constants.DEFAULT_H,
                Constants.MAX_H
            );

            _parameterh = new Parameter<float>(
                Constants.MIN_h,
                Constants.DEFAULT_h,
                Constants.MAX_h
            );
        }

        /// <summary>
        
        /// </summary>
        public float DiameterD
        {
            get => _parameterD.Value;
            set
            {
                if (Validator.ValidateParameter(_parameterD, value) &&
                    Validator.CheckDGreaterThand(value, _parameterd.Value))
                {
                    _parameterD.Value = value;
                }
                else
                {
                    throw new Exception($"{Constants.ERROR_RANGE}. {Constants.ERROR_D_GREATER_d}");
                }
            }
        }

        /// <summary>
       
        /// </summary>
        public float Diameterd
        {
            get => _parameterd.Value;
            set
            {
                if (Validator.ValidateParameter(_parameterd, value) &&
                    Validator.CheckDGreaterThand(_parameterD.Value, value))
                {
                    _parameterd.Value = value;
                }
                else
                {
                    throw new Exception($"{Constants.ERROR_RANGE}. {Constants.ERROR_D_GREATER_d}");
                }
            }
        }

        /// <summary>
        
        /// </summary>
        public float HeightH
        {
            get => _parameterH.Value;
            set
            {
                if (Validator.ValidateParameter(_parameterH, value) &&
                    Validator.CheckHEquals2h(value, _parameterh.Value))
                {
                    _parameterH.Value = value;
                    _parameterh.Value = value / 2;
                }
                else
                {
                    throw new Exception($"{Constants.ERROR_RANGE}. {Constants.ERROR_H_EQUALS_2h}");
                }
            }
        }

        /// <summary>
        
        /// </summary>
        public float Heighth
        {
            get => _parameterh.Value;
            set
            {
                if (Validator.ValidateParameter(_parameterh, value) &&
                    Validator.CheckHEquals2h(_parameterH.Value, value))
                {
                    _parameterh.Value = value;
                    _parameterH.Value = 2 * value;
                }
                else
                {
                    throw new Exception($"{Constants.ERROR_RANGE}. {Constants.ERROR_H_EQUALS_2h}");
                }
            }
        }

        /// <summary>
        
        /// </summary>
        public void PrintInfo()
        {
            Console.WriteLine($"Поршень: D={DiameterD}мм, d={Diameterd}мм, H={HeightH}мм, h={Heighth}мм");
        }
    }
}