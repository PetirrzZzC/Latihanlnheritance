Siswa Fathir = new Siswa("Fathir", "anandafathir30@gmail.com", "ppapa", "siswa", "XPG 2");

Guru Bias = new Guru("Bias", "bias@gmail.com", "1111", "guru", "PPLG");

Fathir.TampilkanInfo();
Fathir.SubmitTugas();

Console.WriteLine();

Bias.TampilkanInfo();
Bias.NilaiTugas();


class User
{
    public string Name;
    public string Email;
    public string Password;
    public string Role;

    public User(string name, string email, string password, string role)
    {
        Name = name;
        Email = email;
        Password = password;
        Role = role;
    }
    public void TampilkanInfo()
    {
        Console.WriteLine("Menampilkan info User. . .");
        Console.WriteLine($"Nama: {Name}");
        Console.WriteLine($"Role: {Role}");
    }

}

class Siswa : User
{
    public string NamaKelas;
    public Siswa(string name, string email, string password, string role, string namaKelas) : base(name, email, password, role)
    {
        NamaKelas = namaKelas;
    }

    public void SubmitTugas()
    {
        Console.WriteLine($"Siswa {Name} sudah mengumpulkan semua tugas");
    }
}

class Guru : User
{
    public string Mapel;
    public int Nilai;

    public Guru(string name, string email, string password, string role, string mapel) : base(name, email, password, role)
    {
        Mapel = mapel;
    }

    public void NilaiTugas()
    {
        Console.WriteLine($"Guru {Name} sudah menilai semua tugas {Mapel}");
    }
}