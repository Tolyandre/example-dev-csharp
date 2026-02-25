using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AuthService.Domain;

public class AuthService
{
    private readonly IInsuranceAgents agents;
    private readonly AppSettings appSettings;

    public AuthService(IInsuranceAgents agents, IOptions<AppSettings> appSettings)
    {
        this.agents = agents;
        this.appSettings = appSettings.Value;
    }

    public AuthResult Authenticate(string login, string pwd)
    {
        if (login == null)
        {
            return null;
        }
        
        var agent = agents.FindByLogin(login);

        if (agent == null)
        {
            return null;
        }

        if (!agent.PasswordMatches(pwd))
        {
            return null;
        }

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(appSettings.Secret);
        var isAdmin = agent.Login == "admin";
        var userRole = isAdmin ? "ADMIN" : "SALESMAN";
        var roles = isAdmin 
            ? new[] { "ADMIN", "USER" } 
            : new[] { "SALESMAN", "USER" };

        var claims = new List<Claim>
        {
            new("sub", agent.Login),
            new Claim(ClaimTypes.Name, agent.Login),
            new Claim("avatar", agent.Avatar),
            new Claim("userType", userRole)
        };
        
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
            
        return new AuthResult
        (
            tokenHandler.WriteToken(token),
            agent.Login,
            roles,
            agent.Avatar,
            userRole,
            tokenDescriptor.Expires!.Value
        );
    }

    public InsuranceAgent AgentFromLogin(string login)
    {
        if (login == null)
        {
            return null;
        }
        
        return agents.FindByLogin(login);
    }
}
