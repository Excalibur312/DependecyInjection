using DependecyInjection.ConsoleApp;

var cekic = new Cekic();

var civi  = new Civi();

var builder = new Builder(civi, cekic);

builder.BuildHouse();