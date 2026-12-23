# Developer Onboarding Guide

## Welcome to Skky-libs.NET!

This guide helps new developers get up to speed quickly.

## Day 1: Setup

### 1. Environment Setup (30 min)
```bash
# Clone repository
git clone https://github.com/[org]/skky-libs.NET.git
cd skky-libs.NET

# Restore dependencies
nuget restore skky.sln

# Build solution
.\scripts\build.bat Debug
```

### 2. Explore Projects (30 min)
- **skky4**: Core utilities - review base classes and interfaces
- **skkyMVC**: MVC utilities - understand controller helpers
- **skkyWeb**: Web utilities - learn HTTP helpers
- **skkyMVC3**: Legacy code - understand backward compatibility

### 3. Run Tests (15 min)
```bash
.\scripts\test.bat
```

Expected: 50+ tests pass

## Day 1: Learning

### 1. Code Organization (30 min)
- Read ARCHITECTURE.md
- Understand project dependencies
- Review design patterns

### 2. Code Standards (30 min)
- Read CODE_QUALITY.md
- Review naming conventions
- Understand formatting rules

### 3. Testing Approach (30 min)
- Read TESTING.md
- Review test examples
- Understand AAA pattern

## Week 1: First Contribution

### 1. Pick a Task
- Review GitHub issues
- Start with "good first issue"
- Ask for guidance if unsure

### 2. Create Feature Branch
```bash
git checkout -b feature/your-feature
```

### 3. Make Changes
- Follow code quality standards
- Add tests for new code
- Update documentation

### 4. Test Locally
```bash
.\scripts\build.bat Debug
.\scripts\test.bat
.\scripts\format.bat
```

### 5. Submit PR
```bash
git commit -m "feat: Your feature description"
git push origin feature/your-feature
# Create PR on GitHub
```

## Useful Resources

- **Documentation**: See ARCHITECTURE.md, SETUP_GUIDE.md
- **Code Examples**: Review existing tests
- **API Reference**: Check public class documentation
- **Communication**: Ask in PR comments

## Common Tasks

### Add New Utility Function
1. Add to appropriate project (skky4, skkyMVC, skkyWeb)
2. Use extension methods where possible
3. Add unit tests
4. Add XML documentation
5. Update CONTRIBUTING.md if needed

### Fix a Bug
1. Create test that reproduces issue
2. Verify test fails
3. Fix the bug
4. Verify test passes
5. Check for related issues

### Update Documentation
1. Edit relevant .md file
2. Verify formatting
3. Create PR
4. Wait for approval

## Helpful Commands

```bash
# Build solution
.\scripts\build.bat Debug

# Run tests
.\scripts\test.bat

# Format code
.\scripts\format.bat

# View git log
git log --oneline

# Check status
git status

# View changes
git diff
```

## Code Review Tips

When code is reviewed:
- Address feedback promptly
- Ask questions if unclear
- Request re-review when ready
- Learn from feedback

When reviewing others' code:
- Be constructive
- Explain rationale
- Suggest alternatives
- Praise good solutions

## Getting Unstuck

1. Check existing documentation
2. Search issues and PRs
3. Review similar implementations
4. Ask in GitHub issues
5. Ask during team meetings

## Success Metrics (Week 1)

- [ ] Environment set up and builds
- [ ] Tests run successfully
- [ ] Read all documentation
- [ ] Understand project structure
- [ ] Submitted first PR
- [ ] Code review feedback addressed
- [ ] Merged first contribution

---

**Last Updated**: 2026-12-23
