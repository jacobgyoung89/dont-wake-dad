# Don't Wake Dad development instructions

Read this file before every task in this project. Check ROADMAP.md for the approved milestone, GAME_DESIGN.md for intent and CHANGELOG.md for recent decisions. Preserve local work. Stop at milestone boundaries and wait for explicit approval to start the next one.

## Product and scope

Build a first-person, single-player stealth comedy about a child sneaking through a suburban home in 2003. Play ordinary childhood goals with tactical seriousness. Let suspense, small mistakes and household reactions produce the jokes. Keep controls intuitive and routes readable.

Plan for one reusable house, five missions, 30–60 minutes, a free Night 1 demo and a $4.99 Windows Steam release in a 30–45 day solo production window. Cut optional variation before cutting the complete mission loop. Exclude multiplayer, crafting, elaborate inventory, procedural worlds and open-world systems. Treat experiments as proposals until approved. Prove gameplay before spending time on final art.

## Unity workflow

- Use the version in ProjectSettings/ProjectVersion.txt. Preserve URP, Linear color, the Input System, Visible Meta Files and Force Text. Discuss upgrades and new dependencies first. Never add paid dependencies without approval.
- Keep owned assets under Assets/_Game by type per README.md. Use the functional Scripts folders. Put licensed vendor content in Assets/ThirdParty when the vendor supports that location. Record origin, license and attribution. Never use unlicensed content.
- Move assets through Unity and preserve GUIDs. Track .meta files with assets and folders, both package files and ProjectSettings. Keep generated output out of source control. Inspect scene and prefab diffs for unrelated changes.
- Prefer small MonoBehaviours with a single responsibility, explicit references and prefab composition. Use ScriptableObjects for shared definitions when justified. Keep mutable mission state separate so restarting cannot dirty source assets.
- Use readable C# with PascalCase types and methods, camelCase fields and locals, one matching filename per component and private [SerializeField] fields for tuning. Validate required references. Explain unusual constraints in comments.
- Prefer direct calls for local behavior and events for independent listeners. Pair subscriptions with cleanup. Avoid global managers, singleton chains and speculative frameworks.

## Quality and verification

Target 60 FPS on modest Windows gaming hardware, roughly 16.7 ms per frame. Cache references, avoid allocations and scene searches in hot loops, bound physics work and update perception only as often as needed. Profile representative Windows builds before optimizing. Record hardware, resolution, quality level and worst-case routes.

Aim for stylized realism at child eye height. Balance warm practical lights with cool moonlight. Check silhouettes, interactive details and UI at normal monitor brightness. Keep period props, surfaces, sound and animation consistent. Replace blockout assets before release.

For each change review scope and dependencies, compile with the pinned editor and inspect Console errors and new warnings. Test affected scenes and failure paths. For gameplay changes check restart, repeated use and existing missions. Automate deterministic logic when worthwhile. Verify build-sensitive changes on Windows. Report failures and skipped checks explicitly. Never count an unrun test as passing.

At each milestone check every ROADMAP.md criterion, update that file and CHANGELOG.md, and revise README.md or GAME_DESIGN.md when setup or decisions change. Provide a reproducible checklist, results, remaining manual steps, risks and changed files. Mark incomplete criteria openly. Wait for approval before advancing.

