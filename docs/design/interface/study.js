// Offline design study. No attempt or campaign state.
const $ = id => document.getElementById(id);
const stage = $('stage');
const targets = [
  ['Stop the waiter', 10, 30, 'He goes round the other side. The diner stays put.'],
  ['Warn the woman', 26, 48, 'She pulls her skirt clear. Wine stains the cloth. Her dress stays white.'],
  ['Move the glass', 49.1, 54.6, 'His elbow passes through empty air. Her dress stays white.'],
  ['Talk to Marta', 69.8, 60, 'My brother says ice has delayed his ship. Will you read the rest to me?'],
  ['Read the dinner menu', 83.5, 78],
  ['Watch', null, null, 'A man turns. His elbow knocks the glass. The woman stands, red wine running down her white dress.'],
  ['Go to the steward', null, null, 'He is free to hear you. There is a loose sheet on his desk. Someone reaches for the door.'],
  ['Look around', null, null]
];
const fragments = [
  'A waiter approaches. A man turns. His elbow catches a glass.',
  'Wine spreads across a white dress. The woman stands.',
  'Black water. A ship going down. A scrap of newsprint.'
];
// Fixed slots, independent of which person or object has focus.
const responses = [2, 1, 0];
let choosing = false;
let current, focusIndex = 2, fragment = 0, atTable = false, subtitles = true;
let settingsFrom, pausedFrom, pauseFocus, captionOn = true;
const main = document.documentElement;
const isLarge = () => main.classList.contains('large');
const isSolid = () => main.classList.contains('solid');
const screens = ['title','memory','hud'];
// Only the approaching elbow has a deadline. Keep the same fraction left
// when changing pace, looking elsewhere or briefly leaving the page.
const durations = [8, 16, 0];
let pace = 0, decision = null, frame;
function updateTime() {
  if (decision?.deadline == null) return false;
  decision.left = (decision.deadline-performance.now())/(durations[pace]*1000);
  if (decision.left <= 0) {
    focusIndex = 5; // The same spill as Watch, regardless of highlight.
    show('result');
    return true;
  }
  return false;
}
function tick() {
  if (updateTime()) return;
  const seconds = Math.ceil(decision.left*durations[pace]);
  const label = seconds+' s';
  if ($('remaining').textContent !== label) $('remaining').textContent = label;
  $('countdown').style.setProperty('--left',decision.left);
  frame = requestAnimationFrame(tick);
}
function syncTimer() {
  cancelAnimationFrame(frame);
  const timed = decision && durations[pace] && current === 'hud';
  $('countdown').hidden = !timed;
  if (!decision) return;
  decision.deadline = timed && !document.hidden
    ? performance.now()+decision.left*durations[pace]*1000 : null;
  if (decision.deadline !== null) tick();
}
document.addEventListener('visibilitychange',()=>{
  if (!updateTime()) syncTimer();
});
const rows = responses.map((target,index)=>{
  const row = document.createElement('button');
  const key = document.createElement('kbd');
  key.textContent = index+1;
  row.dataset.go = 'act';
  row.setAttribute('aria-keyshortcuts',key.textContent);
  row.append(key, ' '+targets[target][0]);
  row.addEventListener('focus',()=>{
    focusIndex = target;
    drawTarget();
  });
  row.addEventListener('pointermove',event=>{
    if (event.pointerType === 'mouse' && row !== document.activeElement) row.focus();
  });
  $('choices').append(row);
  return row;
});
function setChoices(open) {
  choosing = open;
  if (open && !decision) {
    decision = {left:1};
    syncTimer();
  }
  if (open && !responses.includes(focusIndex)) focusIndex = responses[0];
  $('hud').focus({preventScroll:true});
  drawTarget();
}
function imageBounds() {
  const w = stage.clientWidth, h = stage.clientHeight;
  const width = Math.min(w,h*16/9);
  const height = width*9/16;
  return {width, height, left:(w-width)/2, top:(h-height)*.24};
}
// Hit areas in the still's coordinates. A blank part of the image clears
// the action without cutting off a line that is already being spoken.
function focusAt(event) {
  if (event.target.closest('#menuCard')) return 4;
  const {width,height,left,top} = imageBounds();
  const x = (event.pageX-left)*100/width, y = (event.pageY-top)*100/height;
  if (x < 0 || x > 100 || y < 0 || y > 100) return 7;
  const oval = (cx,cy,rx,ry) => ((x-cx)/rx)**2 + ((y-cy)/ry)**2 <= 1;
  if (oval(49.1,53,5.4,10) || oval(49.1,72,1.6,9) || oval(49.1,80,5.8,2)) return 2;
  if (oval(9.5,11,3,7) || oval(7,32,8.5,19)) return 0;
  if (oval(24,24,8,15) || oval(25,55,10,18)) return 1;
  if (oval(69,21,10,20) || oval(72,50,17,21)) return 3;
  return 7;
}
function drawTarget() {
  const [label,x,y] = targets[focusIndex];
  const quiet = focusIndex === targets.length - 1;
  $('action').hidden = quiet || choosing;
  $('choices').hidden = !choosing;
  if (choosing) rows.forEach((row,i)=>row.setAttribute('aria-current',String(responses[i] === focusIndex)));
  const text = $('action').querySelector('span');
  if (text.textContent !== label) text.textContent = label;
  $('caption').hidden = !subtitles || !captionOn;
  $('aim').hidden = x === null;
  const {width,height,left,top} = imageBounds();
  $('table').style.cssText = 'left:'+left+'px;top:'+top+'px;width:'+width+'px;height:'+height+'px;font-size:'+width*.011+'px';
  if (x === null) return;
  $('aim').style.left = left+width*x/100+'px';
  $('aim').style.top = top+height*y/100+'px';
}
function panel(title, copy, actions) {
  $('heading').textContent = title;
  $('description').textContent = copy;
  $('options').replaceChildren();
  for (const [label,go] of actions) {
    const option = document.createElement('button');
    option.dataset.go = go;
    option.textContent = label;
    $('options').append(option);
  }
}
function show(view, focus) {
  const replay = view === 'result' && decision && (responses.includes(focusIndex) || focusIndex === 5);
  if (view === 'title' || view === 'result') {
    decision = null;
    choosing = false;
  }
  current = view;
  syncTimer();
  if (view === 'title' || view === 'memory') atTable = false;
  if (view === 'hud') atTable = true;
  stage.classList.toggle('supper',atTable);
  const id = screens.includes(view) ? view : 'panel';
  for (const name of [...screens,'panel']) $(name).hidden = name !== id;
  recordArt.show(view === 'title');
  $('panel').classList.toggle('paper',view === 'paper');
  if (view === 'memory') {
    $('vision').textContent = fragments[fragment];
    if (fragment === 2) {
      const headline = document.createElement('strong');
      headline.textContent = 'TITANIC SINKS';
      $('vision').append(headline);
    }
  }
  if (view === 'hud') drawTarget();
  if (view === 'settings') panel('Settings','',[
    ['Text size   ·   '+(isLarge()?'Large':'Standard'),'large'],
    ['Text background   ·   '+(isSolid()?'Solid':'Shaded'),'solid'],
    ['Speech captions   ·   '+(subtitles?'On':'Off'),'subtitles'],
    ['Decision time   ·   '+(durations[pace] ? durations[pace]+' seconds' : 'Unlimited'),'pace'],
    ['Menu motion   ·   '+(recordArt.motion?'On':'Off'),'motion'],
    ['Back','back']
  ]);
  if (view === 'credits') panel('Credits','NEVERWAS  ·  The Vanishing Record\n\nMenu concept supplied by the creator of NEVERWAS. Background and supper artwork adapted or generated with OpenAI. Paper animation and interface built with Codex.',[['Back','fromCredits']]);
  if (view === 'pause') panel('Paused','',[
    ['Resume','resume'],['Settings','settings'],['Controls','controls'],['Main menu','title']
  ]);
  if (view === 'controls') panel('Controls','Click or use arrows to focus. E or Enter acts. Q shows or hides three choices. Press 1, 2 or 3, or select with ↑ ↓ and Enter. Looking away keeps time running. At zero you do nothing. Adjust Decision time in Settings. C toggles captions. Esc pauses or goes back.',[['Back','pause']]);
  if (view === 'quit') panel('Quit NEVERWAS?','',[['Cancel','title'],['Quit','closed']]);
  if (view === 'closed') panel('Preview ended','You can close this tab.',[['Main menu','title']]);
  if (view === 'paper') panel('R.M.S. Titanic','Sunday, 14 April 1912  ·  Dinner',[['Put down','recall']]);
  if (view === 'recall') panel('TITANIC SINKS','I remember the headline. This is the ship.',[['Back to the table','hud']]);
  if (view === 'result') {
    const changed = focusIndex < 3;
    const name = focusIndex === 3 ? 'Marta' : focusIndex === 6 ? 'At the door' : 'At the table';
    panel(name,targets[focusIndex][3] + (changed ? '   “I remember it happening differently. What else can I change?”' : ''),
      [replay ? ['Try the moment again','replay'] : ['Back to the study','hud'],['Read the dinner menu','paper']]);
  }
  const area = $(id);
  if (view !== 'hud') {
    const selected = area.querySelector('[data-go="'+focus+'"]') || area.querySelector('button:enabled');
    selected.focus({preventScroll:true});
    selected.scrollIntoView({block:'nearest'});
  } else if (choosing && focus === 'act') {
    rows[responses.indexOf(focusIndex)].focus({preventScroll:true});
  } else {
    // Restart tab order inside the room after closing a panel.
    area.focus({preventScroll:true});
  }
}
function go(cmd) {
  if (cmd === 'replay') {
    focusIndex = 2;
    show('hud');
    return setChoices(true);
  }
  if (cmd === 'pace') {
    pace = (pace+1)%durations.length;
    return show('settings','pace');
  }
  if (cmd === 'fromCredits') return show('title','credits');
  if (cmd === 'motion') {
    recordArt.motion = !recordArt.motion;
    return show('settings','motion');
  }
  if (cmd === 'next') return ++fragment < fragments.length ? show('memory') : show('hud');
  if (cmd === 'memory') {fragment=0; focusIndex=2; captionOn=true; choosing=false;}
  if (cmd === 'pause' && current !== 'controls') {
    pausedFrom = current;
    pauseFocus = document.activeElement?.dataset.go;
  }
  if (cmd === 'resume') return show(pausedFrom,pauseFocus);
  if (cmd === 'settings') settingsFrom = current;
  if (cmd === 'back') return show(settingsFrom,'settings');
  if (cmd === 'large' || cmd === 'solid' || cmd === 'subtitles') {
    if (cmd === 'subtitles') subtitles = !subtitles;
    else main.classList.toggle(cmd);
    return show('settings',cmd);
  }
  if (cmd === 'act') {
    if (focusIndex === 7) return;
    return show(focusIndex === 4 ? 'paper' : 'result');
  }
  show(cmd);
}
// An inactive choice or empty part of the scene must not steal keyboard focus.
$('title').addEventListener('mousedown',event=>{
  if (!event.target.closest('button:enabled')) event.preventDefault();
});
$('title').addEventListener('pointermove',event=>{
  const item = event.target.closest('button:enabled');
  if (item && event.pointerType === 'mouse' && item !== document.activeElement) item.focus();
});
stage.addEventListener('click',event=>{
  if (updateTime()) return;
  const button = event.target.closest('button');
  if (rows.includes(button)) focusIndex = responses[rows.indexOf(button)];
  if (button && !button.disabled) return go(button.dataset.go);
  if (current !== 'hud' || event.target.closest('#caption,#countdown')) return;
  const {width,height,left,top} = imageBounds();
  // The foreground diner's sleeve stands in for his turn in this still.
  const x = (event.pageX-left)/width, y = (event.pageY-top)/height;
  if (x >= 0 && x < .14 && y > .51+x && y < .77) return setChoices(true);
  focusIndex = focusAt(event);
  setChoices(false);
});
document.addEventListener('keydown',event=>{
  const key = event.key;
  if (event.altKey || event.metaKey || event.ctrlKey) return;
  if (updateTime()) {
    event.preventDefault();
    return;
  }
  const dir = ['ArrowDown','ArrowRight'].includes(key) ? 1 : ['ArrowUp','ArrowLeft'].includes(key) ? -1 : 0;
  if (current === 'hud' && key.toLowerCase() === 'q') {
    event.preventDefault();
    if (!event.repeat) setChoices(!choosing);
  } else if (current === 'hud' && choosing && /^[123]$/.test(key)) {
    event.preventDefault();
    if (!event.repeat) rows[Number(key)-1].click();
  } else if (key === 'Escape') {
    event.preventDefault();
    if (event.repeat) return;
    const back = {hud:'pause',memory:'pause',settings:'back',pause:'resume',controls:'pause',credits:'fromCredits',quit:'title',result:'hud',paper:'hud',recall:'hud'};
    if (back[current]) go(back[current]);
  } else if (dir) {
    event.preventDefault();
    if (current === 'hud') {
      if (choosing && (key === 'ArrowDown' || key === 'ArrowUp')) {
        rows[(responses.indexOf(focusIndex)+dir+rows.length)%rows.length].focus();
        return;
      }
      focusIndex = (focusIndex+dir+targets.length)%targets.length;
      setChoices(false);
    } else {
      const buttons = [...stage.querySelectorAll('section:not([hidden]) button:enabled')];
      const index = buttons.indexOf(document.activeElement);
      buttons[(index+dir+buttons.length)%buttons.length].focus();
    }
  } else if (key === ' ' && current === 'memory') {
    event.preventDefault();
    if (!event.repeat) go('hud');
  } else if (key === 'Enter' || key === ' ' || key.toLowerCase() === 'e') {
    if (current === 'hud' && key === ' ' && !document.activeElement?.dataset.go) {
      event.preventDefault();
      return;
    }
    event.preventDefault();
    if (event.repeat) return;
    if (current === 'hud' && document.activeElement !== $('pauseIcon')) go('act');
    else if (document.activeElement?.dataset.go) go(document.activeElement.dataset.go);
  } else if (current === 'hud' && subtitles && key.toLowerCase() === 'c' && !event.repeat) {
    captionOn = !captionOn;
    drawTarget();
  }
});
window.addEventListener('resize',()=>{if (current === 'hud') drawTarget()});
const previewChoices = location.hash === '#choices';
show(previewChoices || location.hash === '#hud' ? 'hud' : 'title');
if (previewChoices) setChoices(true);
