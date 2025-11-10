using Observer;

Estado e=new Estado();
e.AgregaInte(new Interesados("Clientes"));
e.AgregaInte(new Interesados("Proovedores"));
e.AgregaInte(new Interesados("Sistemas Internos"));
e.AgregaInte(new Interesados("Dashboards"));
e.Publicar();