using System;

/*

//violate code

class email{
    public void send_email(){
        Console.WriteLine("send email.....");
    }
}

class notify : email{
    email e1 = new email();
    public void notify_send(){
        e1.send_email();
    }
}


class program{
    public static void Main(){
        notify n1 = new notify();
        n1.notify_send();
    }
}

*/

//refactor code


interface Inotification{
    void send();
}

class email : Inotification{
    public void send(){
        Console.WriteLine("send email.....");
    }
}


class sms : Inotification{
    public void send(){
        Console.WriteLine("send sms.....");
    }
}


class phone : Inotification{
    public void send(){
        Console.WriteLine("calling.....");
    }
}

class sending_notification{
    Inotification send_by;
    public sending_notification(Inotification send_by){
        this.send_by = send_by;
    }
    void notify_send(){
        send_by.send();
    }
}


class program{
    public static void Main(){
        Inotification n1 = new email();
        sending_notification s_n = new sending_notification(n1);
        n1.send();
    }
}