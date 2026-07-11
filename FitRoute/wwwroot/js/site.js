// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

/* ==========================================================
   FitRoute — Site JS (MVC version)
   Handles: mobile nav, membership tabs, categories render,
   role-picker modal (links to real Account pages).
   ========================================================== */
(function () {
    'use strict';

    const PLANS = {
        user: [
            { name: 'Starter', price: 0, period: 'free', features: ['Browse gyms & coaches', 'Basic profile', 'Community access'] },
            { name: 'Pro', price: 999, period: 'month', popular: true, features: ['Everything in Starter', 'Personalized recommendations', 'Priority booking', 'Nutrition tips'] },
            { name: 'Elite', price: 1999, period: 'month', features: ['Everything in Pro', 'Private coach match', 'Custom meal plans', '24/7 support'] },
        ],
        coach: [
            { name: 'Basic', price: 1499, period: 'month', features: ['Public profile', 'Up to 10 trainees', 'Booking calendar'] },
            { name: 'Growth', price: 2999, period: 'month', popular: true, features: ['Unlimited trainees', 'Featured placement', 'Analytics dashboard', 'Payment processing'] },
            { name: 'Studio', price: 4999, period: 'month', features: ['Everything in Growth', 'Team of coaches', 'Custom branding', 'Priority support'] },
        ],
        gym: [
            { name: 'Local', price: 3999, period: 'month', features: ['Single location', 'Member management', 'Basic analytics'] },
            { name: 'Chain', price: 7499, period: 'month', popular: true, features: ['Up to 5 locations', 'Advanced analytics', 'Coach network access', 'Marketing tools'] },
            { name: 'Enterprise', price: 14999, period: 'month', features: ['Unlimited locations', 'Dedicated manager', 'API access', 'Custom integrations'] },
        ],
    };

    const CATEGORIES = [
        { name: 'Fitness', desc: 'General strength, cardio, and mobility training for all levels.', img: 'https://images.unsplash.com/photo-1518611012118-696072aa579a?auto=format&fit=crop&w=800&q=80', alt: 'Woman working out in a gym' },
        { name: 'Nutrition', desc: 'Personalized meal plans and guidance from certified nutritionists.', img: 'https://images.unsplash.com/photo-1490645935967-10de6ba17061?auto=format&fit=crop&w=800&q=80', alt: 'Fresh healthy meal' },
        { name: 'Bodybuilding', desc: 'Structured programs to build muscle mass and definition.', img: 'https://images.unsplash.com/photo-1583454110551-21f2fa2afe61?auto=format&fit=crop&w=800&q=80', alt: 'Bodybuilder lifting weights' },
        { name: 'Yoga & Mobility', desc: 'Flexibility, breath work, and mindful movement.', img: 'https://images.unsplash.com/photo-1544367567-0f2fcb009e0b?auto=format&fit=crop&w=800&q=80', alt: 'Yoga practitioner' },
        { name: 'CrossFit', desc: 'High-intensity functional training in a supportive community.', img: 'https://images.unsplash.com/photo-1534438327276-14e5300c3a48?auto=format&fit=crop&w=800&q=80', alt: 'CrossFit training with kettlebells' },
        { name: 'Weight Loss', desc: 'Sustainable programs combining training and nutrition.', img: 'https://images.unsplash.com/photo-1571019614242-c5c5dee9f50b?auto=format&fit=crop&w=800&q=80', alt: 'Person running on treadmill' },
    ];

    const $ = (sel, root = document) => root.querySelector(sel);
    const $$ = (sel, root = document) => Array.from(root.querySelectorAll(sel));

    function initNav() {
        const toggle = $('#navToggle');
        const links = $('#navLinks');
        if (!toggle || !links) return;
        toggle.addEventListener('click', () => {
            const open = links.classList.toggle('open');
            toggle.setAttribute('aria-expanded', open);
        });
    }

    function linkFor(role) {
        if (role === 'user') return '/Account/RegisterTrainee';
        if (role === 'gym') return '/Account/RegisterPro?role=Gym';
        return '/Account/RegisterPro?role=Coach';
    }

    function renderPlans(role) {
        const wrap = $('#plans');
        if (!wrap) return;
        wrap.innerHTML = PLANS[role].map(p => `
      <div class="plan ${p.popular ? 'popular' : ''}">
        <h3>${p.name}</h3>
        <div class="plan__price">${p.price === 0 ? '0 EGP' : p.price.toLocaleString() + ' EGP'}<span>${p.price === 0 ? ' / free' : ' / ' + p.period}</span></div>
        <ul>${p.features.map(f => `<li>${f}</li>`).join('')}</ul>
        <a class="btn ${p.popular ? 'btn--ghost' : 'btn--outline'} btn--block" href="${linkFor(role)}">Choose ${p.name}</a>
      </div>
    `).join('');
    }

    function initMembership() {
        if (!$('#plans')) return;
        renderPlans('user');
        $$('.tab').forEach(t => t.addEventListener('click', () => {
            $$('.tab').forEach(x => x.classList.remove('active'));
            t.classList.add('active');
            renderPlans(t.dataset.tab);
        }));
    }

    function initCategories() {
        const wrap = $('#categories');
        if (!wrap) return;
        wrap.innerHTML = CATEGORIES.map(c => `
      <article class="cat">
        <div class="cat__img"><img src="${c.img}" alt="${c.alt}" loading="lazy" /></div>
        <div class="cat__body">
          <h3>${c.name}</h3>
          <p>${c.desc}</p>
        </div>
      </article>
    `).join('');
    }

    function initAuthModal() {
        const modal = $('#authModal');
        const opener = $('#openAuth');
        if (!modal || !opener) return;

        opener.addEventListener('click', () => {
            modal.classList.add('open');
            modal.setAttribute('aria-hidden', 'false');
            document.body.style.overflow = 'hidden';
        });
        modal.addEventListener('click', (e) => {
            if (e.target.hasAttribute('data-close')) closeModal();
        });
        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape' && modal.classList.contains('open')) closeModal();
        });
        function closeModal() {
            modal.classList.remove('open');
            modal.setAttribute('aria-hidden', 'true');
            document.body.style.overflow = '';
        }
    }

    document.addEventListener('DOMContentLoaded', () => {
        const yearEl = $('#year');
        if (yearEl) yearEl.textContent = new Date().getFullYear();
        initNav();
        initMembership();
        initCategories();
        initAuthModal();
    });
})();