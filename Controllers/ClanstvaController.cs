using System.Text.RegularExpressions;
using DrustvenaMreza.Models;
using DrustvenaMreza.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace DrustvenaMreza.Controllers;

[ApiController]
[Route("api/clanstva")]

public class ClanstvaContoller : ControllerBase
{
    private ClanstvoRepository clanstvoRepository = new ClanstvoRepository();
    private GrupaRepository grupaRepository = new GrupaRepository();
    private KorisnikRepository korisnikRepository;
    private readonly GroupMembershipDbRepository _membershipRepository;

    public ClanstvaContoller(
        IWebHostEnvironment environment,
        GroupMembershipDbRepository membershipDbRepository)
    {
        korisnikRepository = new KorisnikRepository(environment);
        _membershipRepository = membershipDbRepository;
    }

    [HttpGet("{grupaId:int}")]
    public IActionResult DobaviKorisnikeGrupe(int grupaId)
    {
        try
        {
            var rezultat = _membershipRepository.GetGroupWithMembers(grupaId);

            if (rezultat is null)
            {
                return NotFound("Grupa nije pronađena.");
            }

            var (grupa, clanovi) = rezultat.Value;
            return Ok(new{grupa, clanovi});
        }
        catch (SqliteException ex)
        {
            Console.Error.WriteLine(ex);
            return Problem(statusCode: 500, detail: "Greška pri čitanju članstva iz baze.");
        }
        catch (FormatException ex)
        {
            Console.Error.WriteLine(ex);
            return Problem(statusCode: 500, detail: "Datum iz baze nije u očekivanom formatu.");
        }
    }
    [HttpPut("{grupaId:int}/korisnici/{korisnikId:int}")]
    public IActionResult DodajKorisnikaUGrupu(int grupaId, int korisnikId)
    {
        const int ForeignKeyConstraint = 787; //SQLite kod za gresku stranog kljuca

        try
        {
            if(!_membershipRepository.AddMember(grupaId, korisnikId))
            {
                return Conflict("Korisnik je već član grupe.");
            }
            return Ok();
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode == ForeignKeyConstraint)
        {
            return NotFound("Grupa ili korisnik nije pronađen.");
        }
        catch (SqliteException ex)
        {
            Console.Error.WriteLine(ex);
        return Problem(statusCode: 500, detail: "Greška pri dodavanju korisnika u grupu.");
        }
    }

    [HttpDelete("{grupaId:int}/korisnici/{korisnikId:int}")]
    public ActionResult UkloniKorisnikaIzGrupe(int grupaId, int korisnikId)
    {
        if (!GrupaRepository.Data.ContainsKey(grupaId))
        {
            return NotFound();
        }

        Korisnik? korisnik = korisnikRepository.DobaviPoId(korisnikId);
        if (korisnik == null)
        {
            return NotFound();
        }

        Clanstvo? clanstvoZaBrisanje = null;

        foreach (Clanstvo clanstvo in ClanstvoRepository.Data)
        {
            if (clanstvo.GrupaId == grupaId && clanstvo.KorisnikId == korisnikId)
            {
                clanstvoZaBrisanje = clanstvo;
                break;
            }
        }


        if (clanstvoZaBrisanje == null)
        {
            return NotFound();
        }
        ClanstvoRepository.Data.Remove(clanstvoZaBrisanje);
        clanstvoRepository.Save();
        return Ok();
    }

}