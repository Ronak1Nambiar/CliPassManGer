using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

const string VaultFile = "vault.dat";

while (true)
{
    Console.WriteLine("\n=== Password Manager ===");
    Console.WriteLine("1) Make a new vault");
    Console.WriteLine("2) Unlock a vault");
    Console.WriteLine("3) Exit");
    Console.Write("Choose: ");
    var choice = Console.ReadLine()?.Trim();

    if (choice == "1")
    {
        if (File.Exists(VaultFile))
        {
            Console.WriteLine("Vault already exists. Delete vault.dat if you want to make it again");
            continue;
        }

        var master = ReadPassword("Create master Password: ");
        var confirm = ReadPassword("Confirm master Password: ");
        if (master != confirm)
        {
            Console.WriteLine("Passwords Do not match");
            continue;
        }

        var vault = new VaultModel();
        SaveVault(vault, master);
        Console.WriteLine("Vault made: vault.dat");
    }
    else if (choice == "2")
    {
        if (!File.Exists(VaultFile))
        {
            Console.WriteLine("No Vault was found. Please Make one");
            continue:
    }

        var master = ReadPassword("Enter master password: ");
        VaultModel? vault;
        try
        {
            vault = LoadVault(master);

        }
        catch (CrptographicException)
        {
            Console.WriteLine("Incorrect master password or corrupted vault.");
            continue;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to open vault: {ex.Message}");
            continue;
        }

        Console.WriteLine("Unlocked!");
        VaultMenu(vault!, master);
    }
    else if (choice == "3")
    {
        break;
    }
    else
    {
        Console.WriteLine("Invaild option");
    }
}

static void VaultMenu(VaultModel vault, string master)
{
    while (true)
    {
        Console.WriteLine("\n=== Vault Menu ===");
        Console.WriteLine("1) List entries");
        Console.WriteLine("2) Add entry");
        Console.WriteLine("3) View enrty");
        Console.WriteLine("4) Delete entry");
        Console.WriteLine("5) Save & lock");
        Console.Write("Select: ");
        var c = Console.ReadLine()?.Trim();

        if (c == "1")
        {
            if (vault.Entries.Count == 0)
            {
                Console.WriteLine("(empty)");
                continue;
            }

            for (int i = 0; i < vault.Entries.Count; i++)
            {
                Console.WriteLine($"{i + 1}) {vault.Entries[i].Name} ({vault.Entries[i].Username}");
            }

        }
    }
}
