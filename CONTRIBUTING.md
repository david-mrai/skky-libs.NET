# Contributing to Skky-libs.NET

## Welcome!

Thank you for your interest in contributing.

## Getting Started

1. **Fork** the repository
2. **Clone** your fork
3. **Create** a feature branch
4. **Make** your changes
5. **Test** thoroughly
6. **Submit** a pull request

## Development Workflow

### Create Feature Branch
```bash
git checkout -b feature/your-feature-name
```

### Code Changes
- Follow code quality standards (see CODE_QUALITY.md)
- Add tests for new functionality
- Update documentation
- Keep commits atomic and focused

### Testing
```bash
# Run all tests
.\scripts\test.bat

# Format code
.\scripts\format.bat

# Build solution
.\scripts\build.bat Debug
```

### Commit Messages
```
feat: Add new validation helper
fix: Resolve null reference in controller base
docs: Update setup guide
test: Add edge case tests for string utilities
```

### Push and Pull Request
```bash
git push origin feature/your-feature-name
# Create PR on GitHub
```

## Code Review

Pull requests are reviewed for:
- ✅ Code quality and standards
- ✅ Test coverage (new tests for new code)
- ✅ Documentation updates
- ✅ Backward compatibility
- ✅ Security considerations

## Testing Requirements

- [ ] Unit tests added for new code
- [ ] All existing tests pass
- [ ] Edge cases covered
- [ ] Integration points tested

## Documentation

- [ ] Code comments explain WHY not WHAT
- [ ] Public APIs have XML documentation
- [ ] README/guides updated if applicable
- [ ] Architecture documentation current

## Project Guidelines

### skky4 (Core)
- Keep minimal dependencies
- Maintain backward compatibility
- Use extension methods for utilities
- Document all public APIs

### skkyMVC / skkyWeb
- Build on skky4 utilities
- Follow MVC conventions
- Include HTML/HTTP examples
- Test with realistic scenarios

### skkyMVC3 (Legacy)
- Maintain compatibility with MVC 3
- Document differences from skkyMVC
- Plan deprecation if applicable
- Support existing implementations

## Questions?

- Check existing documentation
- Review similar implementations
- Ask in pull request comments
- Create GitHub issue for discussions

## Code of Conduct

- Be respectful
- Focus on code, not people
- Welcome diverse perspectives
- Help others learn

---

**Last Updated**: 2026-12-23
