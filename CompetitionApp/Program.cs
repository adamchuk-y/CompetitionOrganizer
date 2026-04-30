using System;
using Microsoft.Extensions.DependencyInjection;
using MyFirstApp.Interfaces;
using MyFirstApp.Services;
using MyFirstApp.UI;

var serviceCollection = new ServiceCollection();
serviceCollection.AddSingleton<IAthleteRepository, SaveOfMemory>();
//краще додати AddSingleton
serviceCollection.AddTransient<IAthleteManager, AthleteManager>();
serviceCollection.AddTransient<DuelSystem>();
serviceCollection.AddTransient<TimedSystem>();

serviceCollection.AddTransient<ConsoleMenu>();
var serviceProvider = serviceCollection.BuildServiceProvider();
var menu = serviceProvider.GetRequiredService<ConsoleMenu>();
menu.Run();