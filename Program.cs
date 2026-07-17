LinqQueries queries = new LinqQueries();

//toda la colleccion
//ImprimirValores(queries.TodaLaColeccion());
    
//libros despues del 2000
//ImprimirValores(queries.LibrosDespuesdel2000());

//libros con mas de 250 paginas y que contienen "in Action" en el titulo
//ImprimirValores(queries.LibrosConMasDe250PaginasInAction());

//todos los libros tienen status
//Console.WriteLine($"Todos los libros tienen status? {queries.TodosLosLibrosTienenStatus()}");

//algun libro fue publicado en 2005?
//Console.WriteLine($"Algun libro fue publicado en 2005? {queries.AlgunLibroFuePublicadoEn2005()}");

//libros de python
//ImprimirValores(queries.LibrosDePython());

//libros de java ascendente
//ImprimirValores(queries.LibrosDeJavaAscendente());

//libros de mas de 450 paginas ordenados por cantidad de paginas
//ImprimirValores(queries.LibrosDeMasDe450PagOrdenadoPorNumPageDescendente());

//los tres libros de java publicados recientemente
//ImprimirValores(queries.TresPirmerosLibrosJavaOrdenadosPorFecha());

//el tercer y cuarto libro con mas de 400 paginas
//ImprimirValores(queries.TercerYCuartoLibroConMasDe400Paginas());

//tres primeros libros filtrados con select
//ImprimirValores(queries.TresPrimerosLibrosDeLaColeccion());

//Cantidad de libros que tienen entre 200 y 500 paginas
//Console.WriteLine($"Cantidad de libros que tienen entre 200 y 500 paginas: {queries.CantidadDeLibrosEntre200y500Paginas()}");

//Fecha del libro mas antiguo
//Console.WriteLine($"Fecha del libro mas antiguo: {queries.FechaDelLibroMasAntiguo().ToShortDateString()}");

//Page count maximo
//Console.WriteLine($"El libro con mayor numero de paginas tiene: {queries.PageCountMaximo()}");

//Libro con menor numero de paginas
// var libroMenorPaginas = queries.LibroConMenorNumeroDePaginas();
// Console.WriteLine($"{libroMenorPaginas.Title} - {libroMenorPaginas.PageCount}");

//Libro con fecha de publicacion mas reciente
//var libroMasReciente = queries.LibroConFechaPublicacionMasReciente();
//Console.WriteLine($"{libroMasReciente.Title} - {libroMasReciente.PublishedDate.ToShortDateString()}");

//suma de paginas de libros entre 0 y 500 paginas
//Console.WriteLine($"Suma de paginas de libros entre 0 y 500 paginas: {queries.SumaDeTodasLasPaginasEntre0y500()}");

//titulos de libros despues del 2015 concatenados
//Console.WriteLine($"Titulos de libros despues del 2015: {queries.TitulosDeLibrosDespuesDel2015Concatatenados()}");

//promedio de caracteres en los titulos 
//Console.WriteLine($"Promedio de caracteres en los titulos: {queries.PromedioCaracteresTitulo()}");
    
//promedio de paginas de todos los libros evitando los libros que no tienen paginas (PageCount = 0)
//Console.WriteLine($"Promedio de paginas: {queries.PromedioDePaginas()}");

//Libros publicados despues del 2000 agrupados por año de publicacion
//ImprimirGrupo(queries.LibrosDespuesDel2000AgrupadosPorAño());

////Diccionario de libros agrupados por primera letra del titulo
//var diccionarioLookup = queries.DiccionarioDeLibrosPorLetra();
//ImprimirDiccionario(diccionarioLookup, 'C');

//Libros filtrados con la clausula join
ImprimirValores(queries.LibrosDespuesDel2005ConMasDe500Paginas());



void ImprimirValores(IEnumerable<Book> listdelibros)
{
    Console.WriteLine("{0, -60} {1, 9} {2, 15}\n", "Titulo", "N. Paginas", "Fecha Publicacion");
    foreach (var item in listdelibros)
    {
        Console.WriteLine("{0, -60} {1, 9} {2, 15}", item.Title, item.PageCount, item.PublishedDate.ToShortDateString());
    }
}   

void ImprimirGrupo(IEnumerable<IGrouping<int,Book>> ListadeLibros)
{
    foreach(var grupo in ListadeLibros)
    {
        Console.WriteLine("");
        Console.WriteLine($"Grupo: { grupo.Key }");
        Console.WriteLine("{0,-60} {1, 15} {2, 15}\n", "Titulo", "N. Paginas", "Fecha publicacion");
        foreach(var item in grupo)
        {
            Console.WriteLine("{0,-60} {1, 15} {2, 15}",item.Title,item.PageCount,item.PublishedDate.Date.ToShortDateString()); 
        }
    }
}

    void ImprimirDiccionario(ILookup<char, Book> ListadeLibros, char letra)
{
    {
        Console.WriteLine("{0,-60} {1, 15} {2, 15}\n", "Titulo", "N. Paginas", "Fecha publicacion");
        foreach(var item in ListadeLibros[letra])
        {
             Console.WriteLine("{0,-60} {1, 15} {2, 15}",item.Title,item.PageCount,item.PublishedDate.Date.ToShortDateString()); 
        }
    }
}