using ConsoleApp40;

MessageHandler messageHandler = new MessageHandler();
Notifier notifier = messageHandler.EmailNotify;
 notifier += messageHandler.SmsNotify;
notifier("Yaqut");
Returner returner = messageHandler.A;
int a = returner(6);
Console.WriteLine(a);
returner += messageHandler.B;
int netice = returner(89);
Console.WriteLine(netice);
