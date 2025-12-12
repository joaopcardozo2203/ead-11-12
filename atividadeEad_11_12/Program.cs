using atividade_11_12;
Materia portugues = new Materia("portugues",7);
Materia matematica = new Materia("matematica",7);
Materia geografia = new Materia("geografia",5);
Materia historia = new Materia("historia",7);
Materia fisica = new Materia("fisica",6);

Materia[] listaMaterias = new Materia[]{portugues,matematica,geografia,historia,fisica};


Materia melhor = new Materia();
for(int i = 0; i < listaMaterias.Length;i++)
{
    for(int j = 0; j < listaMaterias.Length; j++)
    {
        if(listaMaterias[i].Nome == listaMaterias[j].Nome)
        {
            continue;
        }
        else
        {
            if (listaMaterias[i].Nota < listaMaterias[j].Nota)
            {
                melhor = listaMaterias[j];
            }
        }
    }
}
Console.WriteLine("Mostrando as melhores materias com notas de "+melhor.Nota);
for(int i = 0; i < listaMaterias.Length; i++)
{
    if(listaMaterias[i].Nota == melhor.Nota)
    {
        Console.WriteLine(listaMaterias[i].Nome);
    }
}