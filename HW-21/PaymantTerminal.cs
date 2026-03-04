using System;

namespace HW_21;

public class PaymantTerminal
{
   decimal _cashRegister;
   public void CashPayment(decimal cash)
   {
        _cashRegister += cash;
   } 
   public void CardPaymant(Paymantcord card, decimal price)
    {
        card.TakeMoney(price);
    }
}
