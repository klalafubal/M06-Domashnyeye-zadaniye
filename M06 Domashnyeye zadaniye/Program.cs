using System;

namespace Str;
public interface IPaymentStrategy
{
    void Pay(decimal amount);
}
// стратегии
public class BankCardPayment : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Успешная оплата картой на сумму {amount} кромер");
    }
}

public class PayPalPayment : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Успешная оплата Paypalом на сумму {amount} кромер");
    }
}

public class CryptoPayment : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Успешная оплата криптой на сумму {amount} кромер");
    }
}

// контекст
public class PaymentContext
{
    private IPaymentStrategy _paymentStrategy;

    public void SetPaymentStrategy(IPaymentStrategy strategy)
    {
        _paymentStrategy = strategy;
    }

    public void ExecutePayment(decimal amount)
    {
        if (_paymentStrategy == null)
        {
            Console.WriteLine("Стратегия оплаты не выбрана.");
            return;
        }

        _paymentStrategy.Pay(amount);
    }
}

public class ProgramStrategy
{
    public static void Main()
    {
        var context = new PaymentContext();
        decimal amountToPay = 1500m;

        Console.WriteLine("Выберите способ оплаты:");
        Console.WriteLine("1 - Банковская карта");
        Console.WriteLine("2 - PayPal");
        Console.WriteLine("3 - Криптовалюта");

        Console.Write("Ваш выбор: ");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                context.SetPaymentStrategy(new BankCardPayment());
                break;
            case "2":
                context.SetPaymentStrategy(new PayPalPayment());
                break;
            case "3":
                context.SetPaymentStrategy(new CryptoPayment());
                break;
            case "1987":
                Console.WriteLine(" .:r77jjuIKPPZDDDgPb. .            BQQPYvvgBKYBZBBQBBBBPUrJKDQguimK2SgPEUDDQQBggZMqUivdQBBMRBBBBBBQBBBBBBBBBBBQMMMMMgZEr:       :BQ   rEZgEdKq5jsuv7r:\r\n  .r7jSuKbgdDgQgQRMU 71           rBBQQdIBBQ12u::r. :L1:7.7iPBBBZgBBBQQg25sgqQBQBQQBSSBBBBBRBQQDPUJri:ir:ivYBBBBBMRRRsP7r        PBs  .SRggZEZDSUu27r:\r\n  .:i77LjS5qmddEZgm .Br           jBRQQBQ1                     :LPDBBgESIqvi vqEv2RBBBQq7i.                    KBQgZPmss.         RB   :2qmqm5U1v77r:.\r\n    .:ivuU21mPEbdI: BB:           QBQggZU                           :BQgQQgKvJZK5qBR.                           BQQgdPEdL          BB   ium22JUsLi:.  \r\n       :iru1uIPP2i IQB           rBBQZJs:                           vBQQRQggBQMDgQgD                           iBBgQRgQRS:          Bg   :7vvu7ii.    \r\nBd.       .....   :QD       ...  PBBs.7r7.                        iBBQMRRgPZBQQMQgDBBs                         RBRqURggDQBMi        sB.     .        .\r\nBBBgr.            QBi      ..    MBDu....             .. .:::r71sEBBBZv5KPPZZQMRMQRMBBBB2:...::::..:...       .BQP5u1BRMQBBKi        BBr           :iS\r\nBBBQB27::     iSBQBY        .  .gBBPKL..                      ..:vv7Is7JqqL.vBRMQMQBBQQqPL.   ..   .:irrY:.  :BBRKujsgBRRMQbRi       iBBBgr.    :..vBB\r\nvBBBDdBBBBDusBBBBg:      ..   :MBUUZjKi:                           :iJurLdb5JEKQRMQBKj7r.              .:iL5U5PgQZ771bgQQRQBd1r:       ZQBBBgQBBBBDIBB\r\n.jQQQQBQBBBbv7vir         .  .2MKrvjj.  7.                           r5YIPZZu17dZbgSL.                    .7Qs7DBBbLdQgMZgBBQ52::        .i:vBBBBBBQBB\r\n    .:  .. .                 MBBP27.Lr.:.                              :.iiLsI2SbP7:                        rBQBBBQZBEbD5Sq1SQQ2:              .  .:. \r\n                            IBQdRMgL1Ir.                                .::L2u1rvr.                          iP1Ki2U:7Ei.JP12YEmi                     \r\n                           7BMggBBBPvL::                                 ii:rUj7:.                            .i:  j7Y171J7ZLYiqr                     \r\n                          .BBQBQmvvsr:i:                                  :..77rr.                             iKJi:m5v7jisK5L77J                     \r\n                          ZBQQUDm. .                                       isLi:                               :1UJiivirrKrvJPL7r                     \r\n                         JBBgqrir:..                                      .rLjr                                 1QE:. sYv5j7Pb77i:                    \r\n                        :gE5::rri:i..:.                                   rPu:.. .                              iPI7i:JQPEQQmUL: :                    \r\n                        :7Yi. jbdL::j:i:                                .iLLr..                                 irrrqgSdQRMgg277.                     \r\n                       : ..::irrJgbJs..vi.                                                                     :QBErYBPKgQMRQDI:r.                    \r\n                      :r. J:.:r.:rPBq: :vi                                                                     7BBRgPKRERZBMiiP:ir.                   \r\n                     v71EiUgKMPZPEbPr...:i.                                                                   idQQZ171LvdRZg1rS5:Pr:                  \r\n                   .5gr2SImqqDgjEgMUrLrii:i.                                                                 iBBBZQqumMPPdjrqg5q7sqiri                \r\n                 ::1qKQu7BQBRggPuPQq2QEdJivr                                                                .mBBBBBQgBgQQj7RZmuqU:UPiiii              \r\n                JiYPvmP5RBQQRDPQgdBgQPjr.                                     .v2qP5KL                        .7ZBZPMPdIg2vbEm2qMuqd7vi:              \r\n               72JS7rbSKQq7srSIEg2ME7:   .:i:.7:                              iBBRDPui               .. iKIvri. ...rmKum7sIgqPgBdPSBdPr:              \r\n               7sPU::qb:uIIULPdgBPi   :5PBJmmYQY7vvi:i:. .....:                             . .:ivr:vu5qbQBMBKm5vJi...iLqijDRgEgBPvvMBE...            \r\n               IUZ7:.E2iUQmQPZBB5  :LPBBQBrDZ1EdQBMDdbdZPZZBBBBBZgsr..             .  .:I27rrmvsjKMDBBgEQBdqSqZEEqSmji  LPL1PQKJgBq:.rQQi             \r\n              .U7r:v7jU5mQPQBBB. .bQBBQERgZQBDQQBQQQQDDQQQBQBQBQBBBBBBBQQDqJLJbbuSKBBQBBBQBDPRK5KPBgggQZPRgdgRBQQQQQMKmr .EdPgQZ1vEBU:jBgr            \r\n              .v7mK1MqPQQQZBgU .bQBBBEQBggRBRMBBRRRQQBQBQQRQRQMQQBQBBBQBBBBBQBBBBQDBQBQBQBQBQBBBQQggDPRQPRBgQBQQRBQqBBbQS .BBR2dPY.sPZqvs5:           \r\n              .iBdgqmmQBbdBBJ JBBQBB   BQQB:  uQQQBBBBBQBBBQQQQQQQBQBQMMZZZBBgQQBZERQRQQQRQQQQQQQRQDgQRRgBK  2BQBB2  BBbEQ..BQEuDPIiiSQKrrr           \r\n              .vrrrvjDuIgdBP.rQBQBRQ7JRBQQB5:LBQQBQBQQRQRQRBQQQBQBQBBBBBBBMQgPbgQBQQBRPQQBQQQBQBQBQQgQDgMBBPrQBQRBBP1BMgbBB:rBUiEgQdrrugui.           \r\n              .:   7UmZr7q7 .gBQEQBBBBBQBQBBBBBQQRQgggRMQRQQQQQQQQBQBQBBBQBQQDSMBBBBZQDQBBBQBBBQBQBQBQQQBQBBBBBQBBBBBRQ21RBM:7BRDPJ:r:5Y::            \r\n                   :7gRruZ  bBBguBQBBB2EBBBBBBQMgMggDggMgRgQQQQQQQQBQBBBBQQBQqDZggZgDBBBQBQBBBQBBBBBBBBBQQQBBBBBQRmBBBgM1mSQ2:bQBU. rs2v              \r\n                  .ZBJ1I2P:iBBBMbEMDB   BQBQQRQgMgRDMgggMMQMQQQQQQQQBBBBBQQBQMPvdgQRQQQQQQBQBBBBBBBBBQBQBQBQBQBBB  .BQQQQIumQ7:LBBr:Ldq:              \r\n                  .7ri7Jr7 uBPD2PEgEB1.rMgQBQQMggMgRgMgRDMMQQQQQQQQQQBQBQBMQgPDgRRgQQQRQRQQQQBQBQBQBQBQBBBQBQBQBB5:ZBBQQQBbmgvi7sMs.r7r               \r\n                    i7r.:i iKuR571gdBBBBBQRRMgMgMgMgMgMgMgMgRgQMQQBQBQQRQQQQgSMMMgMRQQQRQQQQBQBQBQBQBQBQBQBQBQQQBBBBBBBRQQQBBri. .r7r:                \r\n                            :r1MPuIPmdgQBMgRggERMMMRgRgMgMgMgQMQRQQQQBQBQQRQRdEQMRMRMQRQQQRQQBQBQQQQQBQBQQQQMQgQgQRQRQQQMRBBD.     .                  \r\n                             .v7IYSPgsSIEZggMgQMRZPbQgRgggMgMgRMQRQQBQQQQQQQRgRgMgMDMgMMQRQRQRQRQQQQQQQQRgRgMgMggggDRRQMRQQbY   .                     \r\n                             ..:12ijPPEgZZjmmPmdERdqERMQgQMMgQgRMQMQMQMQRQRQDdMMgMgMgMDggQRQRQRQQBQQRQRQgggggMgRgMgMRQQQQBUm:  ..                     \r\n                              :.:I7vULdqPQdq15qmZmbbmdQQBMMDMgMMRMggRMQRQMQMMEMMRgRgMgRgMgMgRgQMQRQMQRMgMgMgMMMMRRRRRQBDEmS:  .                       \r\n                               ..::ruiiuJjjZqbUmPRbbgdbPdZEEZRDMggggMQQQRQMQgEZggRDDggEgMMgRgRgRMRRRRQMQRQgRMQQQbEQBZU1vr1.      .                    \r\n                                . .:r::iiv7rLuj7vjK1uLIIJjqSmPgEDEMMRZQQQMRQg1KEQggggDQRQgQQQRQQQQBRMdDgRRQBBRMQdJggr7rSI  ..                         \r\n                            .Y.    ::.::. ......:i:iii:rrrYUKmbPPZdDEgDRQQRBDsSQqmQBQRQQRBBRBBBBEKImUqPgSsQBP771SmPrrqsi  .U.                         \r\n                            ::       . .            :....:v7vJKdPu1j2KSSgDBBP:7mssZdPYDKSK1vYII2uLIbmJvj5rvLLu17ri:::i.  .:7i                         \r\n                            :.                            .....:..:rr725J125: .:.:.:..:..  .    ..           ..    .    .7jmr                         \r\n                            ii                                                                                    .   . ..vqr                         \r\n                            rr                                                                                 ...      .7ir2:        .g              \r\n                            :i                                                                                         .:YgI5i         .              \r\n                            .                                                                                         .::irKQL                        ");
                Thread.Sleep(5000);
                return;
            default:
                Console.WriteLine("неверный ввод");
                return;
        }

        context.ExecutePayment(amountToPay);
    }
}