let chart;
const form = document.getElementById('chatForm');
const input = document.getElementById('userMessage');
const messages = document.getElementById('messages');
const sources = document.getElementById('sources');

function addMessage(text, type) {
  const div = document.createElement('div');
  div.className = `message ${type}`;
  div.textContent = text;
  messages.appendChild(div);
  messages.scrollTop = messages.scrollHeight;
}

function drawPie(title, data) {
  document.getElementById('chartTitle').textContent = title || 'Expense by Category';
  const ctx = document.getElementById('categoryChart');
  if (chart) chart.destroy();
  chart = new Chart(ctx, {
    type: 'pie',
    data: { labels: data.map(x => x.category), datasets: [{ data: data.map(x => x.total) }] },
    options: { responsive:true, plugins:{ legend:{ position:'bottom' } } }
  });
}

form.addEventListener('submit', async (e) => {
  e.preventDefault();
  const text = input.value.trim();
  if (!text) return;
  input.value = '';
  addMessage(text, 'user');
  addMessage('Thinking against your Excel transactions...', 'bot');

  const res = await fetch('/Finance/Ask', {
    method:'POST', headers:{ 'Content-Type':'application/json' }, body: JSON.stringify({ message:text })
  });
  const data = await res.json();
  messages.lastChild.remove();
  addMessage(data.answer, 'bot');

  sources.innerHTML = '<b>Retrieved rows</b>' + data.sources.map(s => `<div class="source">${s}</div>`).join('');
  if (data.showPieChart && data.chartData.length) drawPie(data.chartTitle, data.chartData);
});
