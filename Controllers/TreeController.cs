using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ValetaxTest.Data;
using ValetaxTest.DTOs;
using ValetaxTest.Exceptions;
using ValetaxTest.Models;

namespace ValetaxTest.Controllers;

[ApiController]
[Route("api.user.tree")]
[Authorize]
public class TreeController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TreeController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost("get")]
    public async Task<ActionResult<MNode>> GetTree([FromQuery] string treeName)
    {
        var rootNodes = await _context.Nodes
            .Where(n => n.TreeName == treeName && n.ParentNodeId == null)
            .Include(n => n.Children)
            .ToListAsync();

        if (!rootNodes.Any())
        {
            return Ok(new MNode
            {
                Id = 0,
                Name = treeName,
                Children = new List<MNode>()
            });
        }

        // Рекурсия
        var treeDto = new MNode
        {
            Id = 0,
            Name = treeName,
            Children = await BuildTreeStructureAsync(rootNodes)
        };

        return Ok(treeDto);
    }

    [HttpPost("node.create")]
    public async Task<ActionResult> CreateNode(
        [FromQuery] string treeName,
        [FromQuery] long? parentNodeId,
        [FromQuery] string nodeName)
    {
        if (parentNodeId.HasValue)
        {
            var parentNode = await _context.Nodes.FindAsync(parentNodeId.Value);

            if (parentNode == null)
            {
                throw new SecureException("Parent node not found");
            }

            if (parentNode.TreeName != treeName)
            {
                throw new SecureException("Parent node belongs to a different tree");
            }
        }

        // Check for duplicate names among siblings
        var existingSibling = await _context.Nodes
            .AnyAsync(n => n.TreeName == treeName &&
                          n.ParentNodeId == parentNodeId &&
                          n.Name == nodeName);

        if (existingSibling)
        {
            throw new SecureException("A node with this name already exists among siblings");
        }

        var newNode = new Node
        {
            TreeName = treeName,
            ParentNodeId = parentNodeId,
            Name = nodeName
        };

        _context.Nodes.Add(newNode);
        await _context.SaveChangesAsync();

        return Ok();
    }

    [HttpPost("node.delete")]
    public async Task<ActionResult> DeleteNode([FromQuery] long nodeId)
    {
        var node = await _context.Nodes
            .Include(n => n.Children)
            .FirstOrDefaultAsync(n => n.Id == nodeId);

        if (node == null)
        {
            throw new SecureException("Node not found");
        }

        if (node.Children.Any())
        {
            throw new SecureException("You have to delete all children nodes first");
        }

        _context.Nodes.Remove(node);
        await _context.SaveChangesAsync();

        return Ok();
    }

    [HttpPost("node.rename")]
    public async Task<ActionResult> RenameNode(
        [FromQuery] long nodeId,
        [FromQuery] string newNodeName)
    {
        var node = await _context.Nodes.FindAsync(nodeId);

        if (node == null)
        {
            throw new SecureException("Node not found");
        }

        var existingSibling = await _context.Nodes
            .AnyAsync(n => n.TreeName == node.TreeName &&
                          n.ParentNodeId == node.ParentNodeId &&
                          n.Name == newNodeName &&
                          n.Id != nodeId);

        if (existingSibling)
        {
            throw new SecureException("A node with this name already exists among siblings");
        }

        node.Name = newNodeName;
        await _context.SaveChangesAsync();

        return Ok();
    }

    private async Task<List<MNode>> BuildTreeStructureAsync(List<Node> nodes)
    {
        var result = new List<MNode>();

        foreach (var node in nodes)
        {
            var nodeDto = new MNode
            {
                Id = node.Id,
                Name = node.Name,
                Children = new List<MNode>()
            };

            var children = await _context.Nodes
                .Where(n => n.ParentNodeId == node.Id)
                .ToListAsync();

            if (children.Any())
            {
                nodeDto.Children = await BuildTreeStructureAsync(children);
            }

            result.Add(nodeDto);
        }

        return result;
    }
}
