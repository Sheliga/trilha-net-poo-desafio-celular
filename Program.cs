using DesafioPOO.Models;

var nokia = new Nokia("11999990000", "Nokia 3310", "123456789012345", 64);
nokia.Ligar();
nokia.ReceberLigacao();
nokia.InstalarAplicativo("WhatsApp");

var iphone = new Iphone("11988880000", "iPhone 14", "987654321098765", 256);
iphone.Ligar();
iphone.ReceberLigacao();
iphone.InstalarAplicativo("Instagram");
