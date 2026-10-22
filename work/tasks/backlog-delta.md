# Draftroom Backlog Delta

## Purpose and scope

This checklist turns the comparison with the competitor-informed backlog into work that is still missing from Draftroom. Existing writing, formatting, scene navigation, recovery, PDF export, theme, beat board, character, and relationship features are not repeated here.

The AI stories in the source backlog are intentionally kept out of current-release work. Draftroom's agreed first release uses an AI placeholder until subscription tiers, the service backend, provider-key protection, per-user usage controls, and AI data handling are decided.

## Current-release work

### Delta 1: Save edits to the active project automatically

**Backlog coverage:** DR-02, partially present today through manual Save and a recovery copy.

**Acceptance criteria:**
- [x] After a project has a save location, edits are saved to that project automatically after a short idle period (target: within three seconds).
- [x] The UI clearly shows Saving, Saved, and Error states.
- [x] If a save fails, the editor keeps the user's text and explains how to retry.
- [x] A new project without a chosen path continues using recovery snapshots until the user saves it.

**Verification:** Edit, wait, close and reopen standalone and series projects; repeat with the destination temporarily unavailable and confirm the visible draft remains intact.

**Dependencies:** Existing atomic project writes and recovery storage.

### Delta 2: Add an in-app project library

**Backlog coverage:** DR-04, currently missing.

**Acceptance criteria:**
- [x] Show locally saved projects with their title, location, and last-modified time.
- [x] Let the writer rename a project without changing its screenplay content.
- [x] Let the writer archive a project and restore it later.
- [x] Keep archive and restore operations local and available offline.

**Verification:** Create, rename, archive, restore, close, and reopen multiple standalone and series projects.

**Dependencies:** Delta 1 is recommended so unsaved edits are handled before project-management actions.

### Delta 3: Add deliberate project deletion

**Backlog coverage:** DR-23, currently not available as an in-app action.

**Acceptance criteria:**
- [x] Provide a delete action with a clear confirmation naming the project.
- [x] Explain whether deletion affects only the local copy or also a Google Drive copy.
- [x] Never delete a Drive copy without a separate, explicit confirmation.
- [x] Cancel leaves both copies untouched.

**Verification:** Exercise cancel, local-only deletion, and any separately confirmed Drive deletion; verify the remaining copy can still be opened.

**Dependencies:** Delta 2 and a defined local-versus-Drive deletion policy.

### Delta 4: Show useful screenplay counts and advisory warnings

**Backlog coverage:** DR-08, currently missing beyond the page indicator.

**Acceptance criteria:**
- [x] Show live word count, scene count, and current/total page count with clear labels.
- [x] Flag blank scene headings and dialogue without a character cue.
- [x] Keep warnings advisory; do not rewrite or block the script.
- [x] Let a writer navigate from a warning to the relevant line when practical.

**Verification:** Check counts against short and long sample scripts and confirm warnings update after edits, undo, and redo.

**Dependencies:** Structured script elements and scene navigation, which already exist.

### Delta 5: Guide a first-time writer through the first session

**Backlog coverage:** DR-20, partially present through the sample script and AI placeholder copy.

**Acceptance criteria:**
- [x] Give new writers a clear first action and a short explanation of how to start or import a screenplay.
- [x] Explain local saving and recovery in plain language.
- [x] State clearly that AI is a future feature and does not make requests in this release.
- [x] Keep guidance dismissible and do not cover the writing area after dismissal.

**Verification:** Ask a first-time user to create or import a project, enter text, and find the save/recovery explanation without help.

**Dependencies:** None.

### Delta 6: Track a small privacy-safe product funnel

**Backlog coverage:** DR-22, partially present through optional analytics and broad feature-use events.

**Acceptance criteria:**
- [x] With analytics consent enabled and release configuration present, track project creation, first text entry, project reopen, PDF export, and save/open errors.
- [x] Do not send screenplay text, titles, filenames, paths, character or beat details, or prompts.
- [x] Keep analytics off until the user opts in; withdrawing consent stops future events and clears local queued events and the installation identifier.
- [x] Do not add AI events before AI exists.

**Verification:** Inspect allowlisted event payloads with consent on and off, and verify opt-out behavior.

**Dependencies:** Analytics release configuration and privacy notice.

### Delta 7: Resolve the Final Draft import release status

**Backlog coverage:** `.fdx` is listed in the import UI and parser, while the existing product decision defers release pending legal and technical review.

**Acceptance criteria:**
- [ ] Complete legal and technical review before advertising `.fdx` support.
- [x] If it is not cleared for release, remove or disable the `.fdx` import choice until it is cleared.
- [ ] If it is cleared, verify representative imports and report unsupported constructs rather than silently dropping them.

**Release status:** `.fdx` is no longer offered in the import picker or described in the UI. Legal/technical clearance and representative-file verification remain release prerequisites before restoring the choice.

**Verification:** Review import behavior against representative files and record the release decision.

**Dependencies:** Legal and technical review.

## Deferred AI phase

These are product-direction items, not current-release gaps. Keep the Research panel as a non-networking placeholder until the prerequisite decisions are made.

### AI prerequisite: Decide the service and subscription model

- [ ] Define the paid tiers, entitlements, and website subscription-check flow.
- [ ] Define the product backend that holds provider credentials; never put a provider key in the desktop app.
- [ ] Define per-user limits, metering, abuse controls, and what screenplay context is sent and retained.
- [ ] Publish AI data-handling and deletion terms before enabling requests.

### AI feature: Contextual writing assistant and research

- [ ] Provide one conversation per project with explicit new-conversation controls.
- [ ] Let the writer include selected text or the current scene and review exactly what context will be sent.
- [ ] Separate critique, brainstorming, rewrite suggestions, and research responses.
- [ ] Mark research answers as provisional and provide verifiable sources; do not invent citations.

### AI feature: Reviewable, reversible proposals

- [ ] Show original and proposed text without changing the screenplay.
- [ ] Support explicit Approve, Reject, and Revise actions.
- [ ] Reject stale proposals when the target text changed; never overwrite newer writing.
- [ ] Make each approved edit independently undoable and redoable.

### AI feature: Honest service states

- [ ] Show loading, transient failure, retry, usage-limit, and long-context states.
- [ ] Keep writing available while a request is running or failing.
- [ ] Ensure partial or failed responses never alter the screenplay.

## Recommended order

1. Delta 1: automatic project saves and visible save states.
2. Delta 2 and Delta 3: project library and deletion policy.
3. Delta 4 and Delta 5: script quality signals and first-session guidance.
4. Delta 6 and Delta 7: privacy-safe learning events and the `.fdx` release decision.
5. Start the AI prerequisite only after the current-release scope and service decisions are approved.
