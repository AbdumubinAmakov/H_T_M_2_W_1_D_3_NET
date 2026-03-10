using Microsoft.AspNetCore.Mvc;
using Domain.Entities;
using Infrastructure.Interface;
using Infrastructure.Services;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MemberController : ControllerBase
{
    private readonly MemberService memberService = new MemberService();

    // GET: api/member
    [HttpGet]
    public async Task<IActionResult> GetAllMembers()
    {
        var members = await memberService.GetAllMembersAsync();
        return Ok(members);
    }

    // GET: api/member/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetMemberById(int id)
    {
        var member = await memberService.GetMemberByIdAsync(id);

        if (member == null)
            return NotFound("Member not found");

        return Ok(member);
    }

    // POST: api/member
    [HttpPost]
    public async Task<IActionResult> AddMember([FromBody] Member member)
    {
        var id = await memberService.AddMemberAsync(member);
        return Ok(new { MemberId = id });
    }

    // PUT: api/member
    [HttpPut]
    public async Task<IActionResult> UpdateMember([FromBody] Member member)
    {
        var result = await memberService.UpdateMemberAsync(member);

        if (!result)
            return NotFound("Member not found");

        return Ok("Member updated successfully");
    }

    // DELETE: api/member/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMember(int id)
    {
        var result = await memberService.DeleteMemberAsync(id);

        if (!result)
            return BadRequest("Cannot delete member (maybe active borrowings)");

        return Ok("Member deleted successfully");
    }
}