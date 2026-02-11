using DesafioPOO.Models;
using System;


// TODO: Realizar os testes com as classes Nokia e Iphone
Nokia nokia = new Nokia("123456789", "Nokia 3310", "123456789012345", "16GB");
Iphone iphone = new Iphone("987654321", "iPhone 12", "543210987654321", "128GB");
nokia.Ligar();
nokia.ReceberLigacao();
iphone.Ligar();
iphone.ReceberLigacao();
nokia.InstalarAplicativo("WhatsApp");
iphone.InstalarAplicativo("Instagram");

