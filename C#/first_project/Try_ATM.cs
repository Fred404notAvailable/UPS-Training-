using System;

public class DepositError:Exception{
    public DepositError(string msg):base(msg){

    }
}

public class WithdrawtError:Exception{
    public WithdrawtError(string msg):base(msg){
        

    }
}

class Pro{
    public static void Main(string[] args){
        int balance =100000;

        Console.WriteLine("Enter the Choise\n1.Withdraw\n2.Deposite\n3.Check Balance");
        int ch = Convert.ToInt32(Console.ReadLine());

        try{
            if(ch==2){
                Console.WriteLine("Ente the Amount to Deposite");
                int dep = Convert.ToInt32(Console.ReadLine());
                if(dep<1){
               throw new DepositError("Deposite Amount Must be Positive");     
                }
                else{
                    balance+=dep;
                    Console.WriteLine("Deposit Sucessfully availabe bal "+balance);

                }
            }
            else if(ch==1){
                Console.WriteLine("Enter the amout to Withdraw:");
                int with1 = Convert.ToInt32(Console.ReadLine());
                 if(with1>balance){
               throw new WithdrawtError("Insufficient Balence Available balence"+balance);     
                }
                else{
                    balance-=with1;
                    Console.WriteLine("Withdraw Sucessfully availabe bal "+balance);

                }

            }
            else if(ch==3){
                Console.WriteLine("Available balence"+balance);

            }
            
        }
        catch(DepositError ex){
            Console.WriteLine("Custom Exception Caught: " + ex.Message); 
        }
        catch(WithdrawtError ex){
            Console.WriteLine("Custom Exception Caught: " + ex.Message); 
        }
    }
}