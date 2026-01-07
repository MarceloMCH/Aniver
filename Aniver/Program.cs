
using Aniver.Domain.Entities;
using Aniver.EFCore.Context;

using (AniverDbContext context = new AniverDbContext())
{
    context.Database.EnsureDeleted();
    Console.WriteLine("Criando Banco de dados");
    context.Database.EnsureCreated();
    Console.WriteLine("Banco de dados criado com sucesso!");

    CriarUser(context);
    Console.WriteLine("Usuario Criado");


}

Console.ReadKey();
void CriarUser(AniverDbContext context)
{
    var user = new User
    {
        Cpf = "06562666945",
        Notification = true,
        FullName = "Marcelo Machado",
        Email = "Marcelo_mch@outlook.com",
        Phone = "41985034355",
        Password = "98071011",
        BirthData = new DateTime(1998,3,7)
    };
    context.Users.Add(user);
    context.SaveChanges();
}

