using Adapter;

using static System.Net.Mime.MediaTypeNames;

string res = Aplicacion.solicitarCarga();
string adap = Adaptador.Solicitud(res);
Biblioteca.recibeSolicitud(adap);
