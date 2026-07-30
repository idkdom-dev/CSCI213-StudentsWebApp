window.studentsApi = {
  async add() {
    const first = prompt('First name:');
    if (first === null) return;
    const last = prompt('Last name:');
    if (last === null) return;
    const email = prompt('Email (optional):', '');
    if (email === null) return;
    await fetch('/api/students', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ firstName: first, lastName: last, email: email })
    });
    location.reload();
  },
  async edit(id, currentFirst, currentLast) {
    const first = prompt('First name:', currentFirst);
    if (first === null) return;
    const last = prompt('Last name:', currentLast);
    if (last === null) return;
    const email = prompt('Email (optional):', '');
    if (email === null) return;
    await fetch(`/api/students/${id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ id: id, firstName: first, lastName: last, email: email })
    });
    location.reload();
  },
  async delete(id) {
    if (!confirm('Are you sure you want to delete this student?')) return;
    await fetch(`/api/students/${id}`, { method: 'DELETE' });
    location.reload();
  }
};

window.coursesApi = {
  async add() {
    const title = prompt('Course title:');
    if (title === null) return;
    const description = prompt('Description:', '');
    if (description === null) return;
    const credits = prompt('Credits (number):', '3');
    if (credits === null) return;
    await fetch('/api/courses', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ title: title, credits: parseInt(credits, 10) || 0, description: description })
    });
    location.reload();
  },
  async edit(id, currentTitle, currentCredits) {
    const title = prompt('Course title:', currentTitle);
    if (title === null) return;
    const description = prompt('Description:', '');
    if (description === null) return;
    const credits = prompt('Credits (number):', currentCredits);
    if (credits === null) return;
    await fetch(`/api/courses/${id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ id: id, title: title, credits: parseInt(credits, 10) || 0, description: description })
    });
    location.reload();
  },
  async delete(id) {
    if (!confirm('Are you sure you want to delete this course?')) return;
    await fetch(`/api/courses/${id}`, { method: 'DELETE' });
    location.reload();
  }
};
