using KPZ_Lab4.ChainOfResponsibility;
using KPZ_Lab4.Mediator;
using KPZ_Lab4.Memento;
using KPZ_Lab4.Observer;
using System;
using System.Collections.Generic;
using System.Text;

namespace KPZ_Lab4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("===== CHAIN OF RESPONSIBILITY =====");

            SupportHandler basic = new BasicSupportHandler();
            SupportHandler technical = new TechnicalSupportHandler();
            SupportHandler billing = new BillingSupportHandler();
            SupportHandler manager = new ManagerSupportHandler();

            basic.SetNext(technical);
            technical.SetNext(billing);
            billing.SetNext(manager);

            bool resolved = false;

            while (!resolved)
            {
                Console.WriteLine("Оберіть тип проблеми:");
                Console.WriteLine("1 - Загальне питання");
                Console.WriteLine("2 - Технічна проблема");
                Console.WriteLine("3 - Питання оплати");
                Console.WriteLine("4 - З'єднати з менеджером");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();

                resolved = basic.Handle(choice);

                if (!resolved)
                {
                    Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                    Console.WriteLine();
                }
            }

            Console.WriteLine();
            Console.WriteLine("===== MEDIATOR =====");

            var runways = new List<Runway>
            {
                new Runway(),
                new Runway()
            };

            var commandCentre = new CommandCentre(runways);

            var aircraft1 = new Aircraft("Boeing 737", commandCentre);
            var aircraft2 = new Aircraft("Airbus A320", commandCentre);
            var aircraft3 = new Aircraft("F-16", commandCentre);

            aircraft1.Land();
            aircraft2.Land();
            aircraft3.Land();

            aircraft1.TakeOff();

            aircraft3.Land();

            Console.WriteLine();
            Console.WriteLine("===== MEMENTO =====");

            TextEditor editor = new TextEditor("Hello");
            TextHistory history = new TextHistory();

            history.Save(editor.Save());

            editor.Write(", world!");
            Console.WriteLine("Current text: " + editor.GetContent());

            history.Save(editor.Save());

            editor.Write(" This text will be removed.");
            Console.WriteLine("After changes: " + editor.GetContent());

            editor.Restore(history.Undo());
            Console.WriteLine("After first undo: " + editor.GetContent());

            editor.Restore(history.Undo());
            Console.WriteLine("After second undo: " + editor.GetContent());

            Console.WriteLine();
            Console.WriteLine("===== OBSERVER =====");

            LightElementNode button =
                new LightElementNode("button");

            button.AddChild(
                new LightTextNode("Click me"));

            button.AddEventListener(
                "click",
                new ClickEventListener());

            button.AddEventListener(
                "mouseover",
                new MouseoverEventListener());

            Console.WriteLine(button.OuterHTML());

            button.TriggerEvent("click");
            button.TriggerEvent("mouseover");

            Console.ReadKey();
        }
    }
}
