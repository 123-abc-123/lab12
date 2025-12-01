using System;

namespace lab12_1.Fitting
{
    public interface IFittingStrategyFactory
    {
        IFitter CreateFitter(FittingStrategy strategy, params object[] parameters);
        IFitter CreatePolynomialFitter(int degree);
        IFitter CreateGaussianFitter(int gaussianCount, double[] initialParams = null);
    }

    public class FittingStrategyFactory : IFittingStrategyFactory
    {
        public IFitter CreateFitter(FittingStrategy strategy, params object[] parameters)
        {
            return strategy switch
            {
                FittingStrategy.Polynomial => CreatePolynomialFitter(GetDegree(parameters)),
                FittingStrategy.Gaussian => CreateGaussianFitter(
                    GetGaussianCount(parameters),
                    GetInitialParams(parameters)),
                _ => throw new NotSupportedException($"Strategy {strategy} is not supported")
            };
        }

        public IFitter CreatePolynomialFitter(int degree)
        {
            return new PolynomialFittingStrategy(degree);
        }

        public IFitter CreateGaussianFitter(int gaussianCount, double[] initialParams = null)
        {
            return new GaussianFittingStrategy(gaussianCount, initialParams);
        }

        private int GetDegree(object[] parameters)
        {
            if (parameters == null || parameters.Length == 0)
                return 2; // Default degree

            return parameters[0] is int degree ? degree :
                throw new ArgumentException("First parameter must be integer degree");
        }

        private int GetGaussianCount(object[] parameters)
        {
            if (parameters == null || parameters.Length == 0)
                return 1; // Default count

            return parameters[0] is int count ? count :
                throw new ArgumentException("First parameter must be integer Gaussian count");
        }

        private double[] GetInitialParams(object[] parameters)
        {
            if (parameters == null || parameters.Length < 2)
                return null;

            return parameters[1] as double[] ??
                throw new ArgumentException("Second parameter must be double array");
        }
    }
}