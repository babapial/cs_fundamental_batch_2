using System;
//YAGNI  -> you are gonna need it 
// Bad Code  YANGNI violate
public class User
{
    public string name;
    public string emailAddress;
    // Unnecessary method
    public void SendWelcomeEmail()
    {
        
    }

    public void GenerateReferralCode()
    {
        
    }
}
// Good   YAGNI follow
public class User2
{
    public string name;
    public string emailAddress;
}