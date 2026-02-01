// @ts-ignore
import { Given, When, Then } from '@cucumber/cucumber';


import { chromium, Browser, Page } from 'playwright-core';
import { expect } from '@playwright/test';

let browser: Browser;
let page: Page;

Given("l'utilisateur est sur la page de connexion", async function () {
  browser = await chromium.launch();
  page = await browser.newPage();
  await page.goto('http://localhost:5173/login');
});

When("il saisit un nom d'utilisateur valide et un mot de passe valide", async function () {
  await page.fill('input[name="username"]', 'testuser');
  await page.fill('input[name="password"]', 'testpass');
});

When("il clique sur le bouton de connexion", async function () {
  await page.click('button[type="submit"]');
});


Then("il doit être redirigé vers la page d'accueil", async function () {
  await page.waitForURL('http://localhost:5173/');
  expect(page.url()).toBe('http://localhost:5173/');
});

Then("il voit un message de bienvenue", async function () {
  await expect(page.locator('text=Bienvenue')).toBeVisible();
  await browser.close();
});
function expect(arg0: any) {
  throw new Error('Function not implemented.');
}

