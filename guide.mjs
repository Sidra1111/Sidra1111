import React, { useId, useRef, useState } from 'https://esm.sh/react@18.3.1';
import { createRoot } from 'https://esm.sh/react-dom@18.3.1/client?deps=react@18.3.1';

const questions = [
  ['Can I join a full workshop?', 'Yes. Enter an alias to join the waiting list.'],
  ['Who gets a cancelled seat?', 'The first guest on the waiting list gets the seat.'],
  ['Can I undo check-in?', 'Choose Undo check-in beside the guest. The seat stays booked.']
];

function Guide({ items }) {
  const [active, setActive] = useState(null);
  const buttons = useRef([]);
  const prefix = useId();

  function navigate(event, index) {
    if (event.key === 'Escape') setActive(null);
    const step = { ArrowDown: 1, ArrowUp: -1 }[event.key];
    if (!step) return;
    event.preventDefault();
    buttons.current[(index + step + items.length) % items.length].focus();
  }

  return items.map(([question, answer], index) => {
    const expanded = active === index;
    const id = `${prefix}-${index}`;
    return React.createElement('p', { key: question },
      React.createElement('button', {
        type: 'button',
        ref: node => { buttons.current[index] = node; },
        'aria-expanded': expanded,
        'aria-controls': id,
        onClick: () => setActive(expanded ? null : index),
        onKeyDown: event => navigate(event, index)
      }, question),
      React.createElement('span', { id, hidden: !expanded },
        React.createElement('br'), answer)
    );
  });
}

createRoot(document.getElementById('guide')).render(React.createElement(Guide, { items: questions }));
