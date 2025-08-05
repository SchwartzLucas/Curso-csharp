using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioInterfaces.Entities.Services {
    internal class PaypalService : IOnlinePaymentService {

        private const double FeePercentage = 0.02;
        private const double Monthlyinterest = 0.01;


        public double Interest(double amount, int months) {
                return amount * Monthlyinterest * months;
            
        }
        public double PaymentFee(double amount) {
            return amount * FeePercentage;
        }

    }
}
