# Sound, outputs and control

Where the sound lives, how to pick what you hear, and how to drive tussen over OSC. The rules and the ways to reach the hub are in [the skill](../SKILL.md).

## The layers: the sound is the routing, the look is the vibe

- **Everything you hear is saved in the routing**, `~/Music/simply.audio/tussen/routing/default/routing.toml`, whatever vibe plays: gains, mutes, mixes, each output's mix and filter, plugins with their state.
- **A vibe is the look**: `~/Music/simply.audio/tussen/vibes/<name>/vibe.toml` holds the looks, the tempo and what it offers controllers. **A vibe switch changes the look, the offers and the tempo, never the sound.** `tussen.toml`'s `[layers]` names which vibe and routing run (`vibe = "…"`, `routing = "…"`).
- **The layer calls:** `list_layers {layer?}`; `layer_switch {layer: "vibe", name, at: "next_bar"}`; `layer_edit {layer: "vibe", name, edit}` (only `tempo`, `offers` and the looks); `layer_save|layer_lock|layer_revert {layer, name?}`; `layer_new|layer_rename|layer_delete|layer_save_as`; `vibe_try {take, vibe?}`; `reload {config?, vibe?, routing?, inputs?, outputs?}`. Sound uses its own calls: `set_mix_gain`, `add_to_mix`, `update_destination`, `update_input`, `plugin_load`. A routing file edited by hand shows in `changed_on_disk` and `reload {routing}` takes it in.
- `get_state` shows `layers.vibe` (current, pending, dirty, locked) and `layers.routing` (its `missing` lists outputs and channels this machine lacks). `layers.mappings.missing` lists the mixes the mapping rows name that this machine lacks (kind `video_mix` or `mix`); `rebind {from: "<missing mix>", to: "<existing mix of the same kind>"}` points every mapping row naming it at one that exists, as one undo step (the same call rebinds a missing output or channel).
- A breakdown-style move (the mic up, a send narrowed) is a gain, a pad, or a **routing switch**, never a vibe switch (see below).
- A destination's `timing`, an announced device's follow switch and an output's `mute` are in the outputs file; an OSC input's `filter`/`prefix` in the inputs file; inputs' and outputs' `enabled` are saved in their files (see *Inputs and outputs*, below).

## Pick what you hear: mute an output

Main can play on several devices at once (laptop speakers, headphones, the PA). Mute the ones you don't want:

- `update_destination {name, mute: true}` on an `audio_out` output: it fades out and plays silence with its device open, so unmuting is instant. Saved in the outputs file, undoable.
- A pad or OSC can do it live: the action `out/<output>/mute` (or `out/#n/mute`), a switch; over OSC `/tussen/action/out/<output>/mute` with 1 or 0. Live means not saved; an `update_destination {mute}` takes over from it.
- `get_state` shows `destinations[].output.mute` and, while a controller holds it, `live_mute`.

## Effects on one input or one output

`plugin_load {channel: "local·mic", …}` puts an effect on the mic only; on an output, its chain point. The window offers the same from each box's `+ effect`.

## Every action over OSC

- **Fire:** `/tussen/action/<action>` with a float (or int), where `<action>` is any string `list_actions` gives.
  - Switches (mute, solo, `out/…/mute`, `fx/…` switches): on above 0.5, off at or below.
  - Values (gains, pans, `plugin/<slot>/<param>`, `video/<output>/<shader>/<param>`, `knob/<name>`, `osc/<output>/<address>`): follow 0..1.
  - `vibe/…` (`vibe/next`, `vibe/prev`, `vibe/<name>`) and `swap/…`: fire on the rising edge. A vibe action goes through what the running vibe offers.
- **The set list** orders the show: `set_list {"vibes": ["intro", "verse", "drop"]}` (the whole order; `[]` clears it; one undoable edit; `get_state` → `layers.vibe.set`; saved as `tussen.toml` `[set] vibes`). `vibe/next` and `vibe/prev` step through it in that order and **wrap round at its ends**; playing a vibe not in the set, `next` goes to its first and `prev` to its last. **With no set they step through every vibe alphabetically and wrap.** `vibe/<name>` switches to any vibe. `layer_rename` keeps a vibe's place in the set, `layer_delete` takes it out.
- **State back:** a destination subscribed to `/tussen/action/` gets `/tussen/action/<action>/active` and `/armed` (1 or 0) on change, and once when added or on a device's hello. TouchOSC: bind a pad to `/tussen/action/<a>` and its LED to `/tussen/action/<a>/active`.
- **Takes:** actions sent over OSC, and everything a claimed controller does, are recorded as `/tussen/action/<action>` messages and fire again on replay, on time. A latched value is recorded as held. A take started mid-run doesn't fire earlier moves. A layer switch made by an action (`vibe/…`, `routing/…`, `inputs/…`, `outputs/…`, `mappings/…`) isn't fired again as it came in: the take lists it as a switch, which `simply-tussen replay` applies for the vibe and routing (never saving them to `[layers]`), and a replay on a running hub only shows.
- **A take holds its layers.** Each take folder has the five layers' documents as they were when recording started: `inputs.toml`, `outputs.toml`, `routing.toml`, `vibe.toml`, and `mappings/<controller>.toml` (never `tussen.toml`). `list_takes` gives each take's `layers` (the names it started in; absent for older takes) and `switches` (`[{t_us, layer, name}]`). An exported take carries the documents. `simply-tussen replay` plays a take through its own routing and vibe when the machine has ones with those names, and switches them again where it did, without writing them to `tussen.toml`'s `[layers]`. `replay_start` on a running hub changes none of its layers. Inputs, outputs and mappings are never switched by a replay.
- **A controller's live mute:** while a pad holds a mute over the saved one, `get_state` shows `inputs[].channels[].live_mute` (and `destinations[].output.live_mute` for outputs). `update_input {mute}` / `update_destination {mute}` takes it back.

## Video goes through a mix

- A picture goes **input → video mix → output**. `add_input {kind: "camera"}` feeds a video mix by itself (the one an output shows, else the first video mix, else a new `Video 1` put on the first video output showing nothing); then an output shows it (`add_video_output {name, ndi?, window?, display?}` with no `mix` shows the first video mix; pass `"mix": ""` for none). `add_to_mix {mix, input}` / `remove_from_mix` add or remove a camera; `remove_mix {kind: "video", name}` takes one out together with the running vibe's looks on it (one undo step; an output showing it sends black), and on a name with no video mix but looks waiting for it (`layers.vibe.missing`) drops those looks; `rename_mix {kind: "video"|"audio", name, to}` renames one, and the mapping rows naming it (`video/<mix>/…`, `swap/video/<mix>/…`, `mix/<mix>/channel/…`) follow.
- The shaders are the vibe's **looks**, on a mix: shader calls take `mix` (`add_shader {mix, file}`, `set_shader_param {mix, slot, param, value}`, `list_shaders`, `check_shader {mix, slot, source}`, `rename_shader {mix, slot, to}`). `set_mix_inputs {mix, inputs}` sets a mix's cameras; `set_video_mix_audio {mix, audio}` picks the audio mix a video mix goes with: what its shaders' `audio`/`audioFFT` hear and the sound a take records with every output showing it (`main` clears it; `list_shaders` and the state say `audio`); level drives (`{"level": "<mix>"}`) may name any audio mix; `set_video_output {output, mix?, ndi?, window?, display?}` picks what an output shows.
- Where each lives: the mix's cameras in the routing, the looks in the vibe, an output's NDI name and display in the outputs file. A vibe switch changes the looks, never the cameras.
- **A stack, copied and pasted**: `stack_copy {mix}` puts a video mix's whole stack (its looks in order with amounts, params, drives and binds, their shader files, and the running mapping set's rows that play them) on a clipboard that survives a vibe switch and a restart (not an edit, no undo); `stack_paste {mix, controls?}` pastes it onto a video mix of the running vibe in one undo step: it replaces that mix's looks, copies the files into the vibe and renames the rows to this mix (`controls`: `take`, the default, takes a control the rows use; `share` keeps both; `none` brings the looks only); a level drive on the audio the copied mix heard follows what this mix hears. `get_state` → `clipboard.stack` says what is on it.
- **Order**: `reorder {kind, name, index?|before?}` moves one row in its own list, one undo step, saved in the file that holds it: `kind:"input"` (this machine's own inputs, by `hub·channel`; another tussen's, a replay's and plugged-in devices keep their place), `"output"` (an audio output among the audio outputs, a video output among the video outputs), `"audio_mix"` (your own mixes; `main` stays first), `"video_mix"`. `index` counts from 0 among those that move; `before` names the row it goes in front of; neither puts it last. A `state_patch` carries a list whose members only moved as the whole list at its path (`"mixes"`, `"inputs/local/channels"`, `"destinations"`, `"video"`, `"video_mixes"`).
- Actions keep their form: `video/<mix>/<look>/<param>`, `swap/video/<mix>/shader|input|fade/…`.

## Mapping sets

- Controller mappings come in **sets**: `~/.config/tussen/mappings/<set>/<controller>.toml`. `tussen.toml`'s `[layers] mappings = "<set>"` names the one running (`default` when absent).
- `layer_switch {layer: "mappings", name}` switches **at once** (never on the bar): live values stay, a Pickup control waits to meet its new target, and it isn't an undo step. Actions `mappings/<set>`, `mappings/next`, `mappings/prev`, from a pad or OSC.
- `list_layers {layer: "mappings"}`; `layer_new {layer: "mappings", name, from?}`, `layer_save_as`, `layer_rename`, `layer_delete` (never the running set). Rows are edited with `set_controller_mapping`, which writes the running set's file.
- `get_state`'s `layers.mappings.current` names the running set; `folders.mappings.problem` says when an old `~/.config/tussen/controllers/` folder still needs moving to `mappings/default/` (until then controllers play their model's defaults and edits aren't saved).

## Routings: switch the sound on the bar

- **Routings are a library**: `~/Music/simply.audio/tussen/routing/<name>/routing.toml`, plugin states in `plugins/` beside each. One runs (`[layers] routing`, absent: `default`). `list_layers {layer: "routing"}` lists them.
- **Switch by hand, on the grid**: `layer_switch {layer: "routing", name, at: "next_bar"}` (or `"next_beat"`, `"now"`). It answers `preparing: true`; `layers.routing.pending` shows it until it lands. Clickless: gains cross a seam, plugin chains swap on the line, and a plugin both routings share keeps playing. `layer_cancel {layer: "routing"}` calls it off. **Never an undo entry**: switch back to undo it. Nothing switches a routing by itself (no vibe, no jam).
- **A breakdown that changes the sound** is a routing: `layer_new {layer: "routing", name: "breakdown"}` copies the running one as it is live (`from: "empty"` or another routing's name otherwise); switch to it, edit with the usual sound calls (they write the running routing), switch back. Also `layer_save_as`, `layer_rename`, `layer_delete` (not the running one), `layer_load`, `layer_lock`. A routing is edited only while it runs.
- **Actions**: `routing/next`, `routing/prev`, `routing/<name>` switch on the next bar. **One pad, vibe and routing together**: two mapping rows on the control, `vibe/<name>` and `routing/<name>`; both land on the same bar.
- Undo follows the routing an edit was made in. `vibe_try {take, vibe?, routing?}` tries a take through any routing.

## Inputs and outputs: this machine's rig, switched at once

- **The files.** Inputs live in `~/.config/tussen/inputs/<name>.toml`, outputs in `~/.config/tussen/outputs/<name>.toml`; `tussen.toml` is only the machine (ports, sample rate, folders, and `[layers] inputs`/`outputs`, `default` unless set). Edits find their file: `add_input`, `update_input`, `set_input_offset`, `set_enabled {input, enabled}` write the inputs; `add_destination`, `update_destination` (target, timing, offset, channels, mute), `set_signal_delay`, `set_device_delay`, `add_video_output`, `set_enabled {output, enabled}` write the outputs. A destination's filter or mix still writes the routing.
- **The library.** `list_layers {layer: "inputs"|"outputs"}`; `layer_new {layer, name, from?}` (`current` as live, `empty`, or another file's name), `layer_save_as` (then runs), `layer_rename`, `layer_delete` (never the running one), `layer_lock {layer, locked, name?}`, `layer_save`, `layer_revert`. No `layer_open`/`layer_edit`: these files are edited while they run.
- **Look before you switch**: `layer_load {layer: "outputs", name}` changes nothing and lists `changes`, each with `what` in words (*room: Fake Speakers → Fake Headphones*, *td: unchanged*).
- **Switch**: `layer_switch {layer: "outputs", name: "pa"}` (or `inputs`), at once; `at` is refused, since opening a device isn't sample-exact. Only what differs changes: an output with the same name and target keeps running (td is never reconnected), one with new channels, mute or offset changes in place, one on another device opens there first while the old one fades out over a second. Dropped channels fade out, new ones fade in; the sample clock follows the outputs file. The answer lists the changes plus `skipped` (`[midi]`, `[pad]`, `[ndi]` take at the next start). `[layers]` is written, so the hub starts in it.
- **Never an undo entry**: switch back. An edit made while another inputs or outputs file ran can't be undone until you switch back to it.
- **Actions**: `outputs/<name>`, `outputs/next`, `outputs/prev`, and `inputs/…` the same, at once (`list_actions`, kind `layer`).
- `get_state`'s `layers.inputs` and `layers.outputs` say which file runs, whether it is a file yet (`origin`), locked or dirty. A file edited by hand shows in `changed_on_disk`; `reload {inputs?, outputs?}` takes it in.

